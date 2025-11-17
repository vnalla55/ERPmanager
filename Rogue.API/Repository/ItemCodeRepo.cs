using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Graph.Models;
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
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IItemCodeRepo
    {
        /// <summary>
        /// Get all item code from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllItemCode(SearchRequestModel searchRequest);

        ApiResponseModel GetAllItemCodeChild(SearchRequestModel searchRequest);

        /// <summary>
        /// Get item code by perticular item code id from database.
        /// </summary>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemCode(Guid itemCodeId);

        /// <summary>
        /// Get item price cost info by perticular item price cost info id from database.
        /// </summary>
        /// <param name="priceCostInfoId">The ItemPriceCostInfo identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemPriceCostInfo(long priceCostInfoId);

        /// <summary>
        /// Get item tax rate detail by perticular item item tax rate detail id from database.
        /// </summary>
        /// <param name="Id">The ItemTaxRatesDetail identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemTaxRatesDetail(Guid Id);

        /// <summary>
        /// Get item detail based on itemcodeid and vendorid from database.
        /// </summary>
        /// <param name="VendorId">The ItemTaxRatesDetail identifier.</param>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ItemDetailViewModel GetItemDetail(long VendorId, Guid itemCodeId);

        /// <summary>
        /// Insert or update item code in database.
        /// </summary>
        /// <param name="request"><see cref="ItemCodeViewModel"/>The ItemCode model.</param>
        /// <param name="changesMadeBy">The current user login username.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveItemCode(ItemCodeViewModel request, string userid, string changesMadeBy);

        /// <summary>
        /// Insert or update item code in database from vendor pannel.
        /// </summary>
        /// <param name="request"><see cref="ItemCodeViewModel"/>The ItemCode model.</param>
        /// <param name="changesMadeBy">The current user login username.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel VendorSaveItemCode(ItemCodeViewModel request, string changesMadeBy);

        /// <summary>
        /// Check item code duplicate exist or not in database
        /// </summary>
        /// <param name="itemCode">The ItemCodeName identifier.</param>
        /// <param name="itemCodeId">The lease ItemCode identifier.</param>
        /// <param name="itemDescription">The ItemDescription identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateItemCodeName(string itemCode, Guid itemCodeId, string itemDescription);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ItemCodeViewModel"/> object.
        /// </returns>
        ItemCodeViewModel Add();

        /// <summary>
        /// Change Item Code status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Change Price Cost Info status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectWithIdBigIntViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangePriceCostInfoApprovedStatus(ApproveRejectWithIdBigIntViewModel request, Guid adminUserId);

        /// <summary>
        /// Change Item Tax Rate status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeItemTaxRatesDetailApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Fill Vendor and UOM for Customer and Vendor 
        /// </summary>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ItemPriceCostInfoViewModel AddItemPriceCostInfo(long? vendorId);

        /// <summary>
        /// Fill Vendor and Tax 
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ItemTaxRatesDetailViewModel AddItemTaxRateDetail();

        /// <summary>
        /// Delete item code by perticular item code id from database.
        /// </summary>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteItemCode(Guid itemCodeId);
        ApiResponseModel AllDelete(List<Guid> ids);
        ApiResponseModel DeleteCheckItemCode(Guid itemCodeId);

        /// <summary>
        /// Fill list of item code based on item class id.
        /// </summary>
        /// <param name="itemClassId">The ItemClass identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillItemCode(long itemClassId);

        /// <summary>
        /// Get UOM and item price based on vendorId,itemCodeId and unitOfMeasureId
        /// </summary>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <param name="unitOfMeasureId">The UOMforCustomerAndVendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPrice(long vendorId, Guid itemCodeId, Guid unitOfMeasureId);

        /// <summary>
        /// Get Item Price Cost Info based on ItemCodeId and VendorId
        /// </summary>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <param name="VendorId">The Vendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorUnitList(Guid itemCodeId, long VendorId);

        /// <summary>
        /// Get Item Price Cost Info like Price,UnitOfMeasureName etc.. based on ItemCodeId and VendorId
        /// </summary>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <param name="VendorId">The Vendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorItemTaxesList(Guid itemCodeId, long VendorId);

        /// <summary>
        /// Get UOM of vendor from vendor pannel
        /// </summary>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUnitForVendor(long vendorId);

        /// <summary>
        /// Get UOM of vendor from vendor pannel
        /// </summary>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUnitForCustomer(long customerId);

        /// <summary>
        /// Delete price cost info by perticular afe number id from database.
        /// </summary>
        /// <param name="id">The ItemPriceCostInfo identifier.</param>
        /// <param name="changesMadeBy">The current login user identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeletePriceCostInfo(long id, string changesMadeBy);

        /// <summary>
        /// Check Item Code duplicate exist or not in database
        /// </summary>
        /// <param name="itemcodeId">The ItemCode identifier.</param>
        /// <param name="itemCategoryId">The ItemCategory location identifier.</param>
        /// <param name="itemDescription">The ItemDescription identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateItemCodeNameDescribation(Guid itemcodeId, long itemCategoryId, string itemDescription);

        /// <summary>
        /// Get ItemCode history like insert,update,delete or approve/reject etc. based on history id
        /// </summary>
        /// <param name="historyId">The ItemCodeHistory identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ViewHistoryDetail(Guid historyId);

        /// <summary>
        /// This is use for grid column item category dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemCategoryFilter();

        /// <summary>
        /// This is use for grid column item class dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemClassFilter();

        /// <summary>
        /// This is use for grid column item description dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemDescriptionFilter();

        /// <summary>
        /// This is use for grid column item code dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemCodeFilter();

        /// <summary>
        /// This is use for grid column gl code income dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetGLCodeIncomeFilter();

        /// <summary>
        /// This is use for grid column gl code expense dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetGLCodeExpenseFilter();

        /// <summary>
        /// Adds or edits an more item's details for a specified item.
        /// </summary>
        /// <param name="itemId">The unique identifier of the itemcode to which the item is being added or edited.</param>
        /// <returns><see cref="ApiResponseModel"/>An ApiResponseModel object containing the result of the operation, including the updated or newly created ProjectEmployeeDetailViewModel.</returns>
        ApiResponseModel AddEditMoreItem(Guid itemId, Guid detailTableId, string itemName);

        /// <summary>
        /// Fill  UOM for Customer 
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        CustomerPriceSheetDetailViewModel AddCustomerItemPriceCostInfo(long? vendorId);

        ApiResponseModel GetPriceCostInfo(ItemPriceCostInfoSearchRequestViewModel searchRequest);
        ApiResponseModel GetCustomerPriceSheet(CustomerPriceSheetDetailSearchRequest searchRequest);

        ApiResponseModel ItemPriceConstDuplicateCheck(Guid ItemCodeId, long VendorId, Guid UOMforCustomerAndVendorId, long PriceCostInfoId);

        ApiResponseModel CustomerPriceCostDuplicateCheck(Guid id, Guid uOMForCustomerAndVendorId, Guid itemCodeId, long customerId);

        ApiResponseModel ImportExcelSave(List<ItemCodeListViewModel> request, Guid adminUserId);
    }

    public class ItemCodeRepo : IItemCodeRepo
    {
        private readonly ILogger<ItemCodeRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly IQuickbookRepository _quickbookRepository;

        public ItemCodeRepo(ILogger<ItemCodeRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, IBackgroundJobClient backgroundJobClient, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, IQuickbookRepository quickbookRepository)
        {
            _logger = logger;
            db = _db;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _backgroundJobClient = backgroundJobClient;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _quickbookRepository = quickbookRepository;
        }

        public ApiResponseModel GetAllItemCode(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ItemCodeListViewModelData itemCodeListViewModelData = new ItemCodeListViewModelData();
                List<ItemCodeListViewModel> model = db.Set<ItemCodeListViewModel>()
                    .FromSqlRaw("EXEC dbo.SP_Datatable_ItemCode")
                    .ToList()
                    .OrderBy(s => s.ItemCodeName)
                    .ToList();
                IQueryable<ItemCodeListViewModel> itemCodeListViewModels = model.AsQueryable<ItemCodeListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    itemCodeListViewModels = itemCodeListViewModels.Where(e => e.ItemCodeName.ToLower().Contains(searchTextLower) || (!string.IsNullOrEmpty(e.ItemDescription) && e.ItemDescription.ToLower().Contains(searchTextLower))
                    || (!string.IsNullOrEmpty(e.ItemCategoryFullQualifiedName) && e.ItemCategoryFullQualifiedName.ToLower().Contains(searchTextLower)) || (!string.IsNullOrEmpty(e.ItemClassName) && e.ItemClassName.ToLower().Contains(searchTextLower))
                    || (!string.IsNullOrEmpty(e.GLCodeExpense) && e.GLCodeExpense.ToLower().Contains(searchTextLower)) || (!string.IsNullOrEmpty(e.GLCodeIncome) && e.GLCodeIncome.ToLower().Contains(searchTextLower))
                    || (!string.IsNullOrEmpty(e.StatusText) && e.StatusText.ToLower().Contains(searchTextLower)));
                }
                itemCodeListViewModels = itemCodeListViewModels.ApplyFiltering(searchRequest.request.Filters);
                itemCodeListViewModelData.Total = itemCodeListViewModels.Count();
                itemCodeListViewModels = itemCodeListViewModels.ApplySorting(searchRequest.request.Sorts);
                itemCodeListViewModels = itemCodeListViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                itemCodeListViewModelData.Data = itemCodeListViewModels.ToList();

                //foreach (var item in itemCodeListViewModelData.Data)
                //{
                //    item.ItemCategoryName = GetRecursiveCategoryNames(item.ItemCategoryId);
                //}
                response.Data = itemCodeListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetAllItemCode - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAllItemCodeChild(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ItemCodeListViewModelData itemCodeListViewModelData = new ItemCodeListViewModelData();
                List<ItemCodeListViewModel> model = db.Set<ItemCodeListViewModel>()
                    .FromSqlInterpolated($"EXEC dbo.SP_Datatable_ItemCodeChild @ItemCodeId={searchRequest.ItemCodeId}")
                    .ToList()
                    .OrderBy(s => s.ItemCodeName)
                    .ToList();
                IQueryable<ItemCodeListViewModel> itemCodeListViewModels = model.AsQueryable<ItemCodeListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    itemCodeListViewModels = itemCodeListViewModels.Where(e => e.ItemCodeName.ToLower().Contains(searchTextLower) || (!string.IsNullOrEmpty(e.ItemDescription) && e.ItemDescription.ToLower().Contains(searchTextLower))
                    || (!string.IsNullOrEmpty(e.ItemCategoryFullQualifiedName) && e.ItemCategoryFullQualifiedName.ToLower().Contains(searchTextLower)) || (!string.IsNullOrEmpty(e.ItemClassName) && e.ItemClassName.ToLower().Contains(searchTextLower))
                    || (!string.IsNullOrEmpty(e.GLCodeExpense) && e.GLCodeExpense.ToLower().Contains(searchTextLower)) || (!string.IsNullOrEmpty(e.GLCodeIncome) && e.GLCodeIncome.ToLower().Contains(searchTextLower))
                    || (!string.IsNullOrEmpty(e.StatusText) && e.StatusText.ToLower().Contains(searchTextLower)));
                }
                itemCodeListViewModels = itemCodeListViewModels.ApplyFiltering(searchRequest.request.Filters);
                itemCodeListViewModelData.Total = itemCodeListViewModels.Count();
                itemCodeListViewModels = itemCodeListViewModels.ApplySorting(searchRequest.request.Sorts);
                itemCodeListViewModels = itemCodeListViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                itemCodeListViewModelData.Data = itemCodeListViewModels.ToList();

                response.Data = itemCodeListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetAllItemCodeChild - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetItemCode(Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ItemCodeViewModel itemCodeViewModel = (from a in db.ItemCode
                                                       where a.Status != (int)StatusEnum.Deleted
                                                       && a.ItemCodeId == itemCodeId
                                                       select new ItemCodeViewModel()
                                                       {
                                                           ItemCodeId = a.ItemCodeId,
                                                           ItemCodeName = a.ItemCodeName,
                                                           ItemDescription = a.ItemDescription,
                                                           ItemCategoryId = a.ItemCategoryId.Value,
                                                           ItemClassId = a.ItemClassId,
                                                           JobTicketCategoryId = a.JobTicketCategoryId,
                                                           StockedItems = a.StockedItems,
                                                           IsCustomerRate = a.IsCustomerRate,
                                                           IsTaxable = a.IsTaxable,
                                                           GLCodeIdIncome = a.GLCodeIdIncome,
                                                           GLCodeIdExpense = a.GLCodeIdExpense.Value,
                                                           ApprovedStatus = a.ApprovedStatus,
                                                           ApprovedBy = a.ApprovedBy,
                                                           RejectReason = a.RejectReason,
                                                           CreatedBy = (Guid)a.CreatedBy,
                                                           CreatedDate = a.CreatedDate,
                                                           UpdatedBy = a.UpdatedBy,
                                                           UpdatedDate = a.UpdatedDate,
                                                           Status = a.Status,
                                                           SerialNumber = a.SerialNumber,
                                                           ItemDescriptionTitle = a.ItemDescription,
                                                           ItemName = a.ItemName,
                                                           GLCodeIdExpenseNonBillable = a.GLCodeIdExpenseNonBillable,
                                                           ParentItemCodeId = a.ParentItemCodeId,
                                                           RequiredImageCount = a.RequiredImageCount
                                                       }).FirstOrDefault();
                if (itemCodeViewModel != null)
                {
                    //itemCodeViewModel.ItemPriceCostInfos = (from pci in db.ItemPriceCostInfo
                    //                                        join vm in db.VendorMaster on pci.VendorId equals vm.Id into cc
                    //                                        from venmstr in cc.DefaultIfEmpty()
                    //                                        join a in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals a.Id into aa
                    //                                        from uomcv in aa.DefaultIfEmpty()
                    //                                        where pci.ItemCodeId == itemCodeViewModel.ItemCodeId
                    //                                        orderby venmstr.VendorName, uomcv.UnitOfMeasureName
                    //                                        select new ItemPriceCostInfoViewModel
                    //                                        {
                    //                                            UniqueId = Guid.NewGuid(),
                    //                                            PriceCostInfoId = pci.PriceCostInfoId,
                    //                                            ItemCodeId = pci.ItemCodeId,
                    //                                            VendorId = pci.VendorId,
                    //                                            VendorName = venmstr.VendorName,
                    //                                            Price = pci.Price,
                    //                                            UOMforCustomerAndVendorId = pci.UOMforCustomerAndVendorId,
                    //                                            UnitOfMeasureName = uomcv.UnitOfMeasureName,
                    //                                            ApprovedStatus = pci.ApprovedStatus,
                    //                                            ApprovedBy = pci.ApprovedBy,
                    //                                            RejectReason = pci.RejectReason,
                    //                                            AddEditAction = pci.AddEditAction,
                    //                                        }).ToList();
                    //itemCodeViewModel.CustomerItemPriceCostInfos = (from cpd in db.CustomerPriceSheetDetail
                    //                                                join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                    //                                                join cu in db.Customer on cp.CustomerId equals cu.CustomerId into cus
                    //                                                from cumstr in cus.DefaultIfEmpty()
                    //                                                join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                    //                                                where cpd.IsDeleted == false
                    //                                                && cpd.ItemCodeId == itemCodeViewModel.ItemCodeId
                    //                                                select new CustomerPriceSheetDetailViewModel()
                    //                                                {
                    //                                                    UniqueId = Guid.NewGuid(),
                    //                                                    Id = cpd.Id,
                    //                                                    CustomerPriceSheetId = cpd.CustomerPriceSheetId,
                    //                                                    ItemCodeId = cpd.ItemCodeId,
                    //                                                    CustomerId = cp.CustomerId,
                    //                                                    CustomerName = cumstr.CustomerName,
                    //                                                    UOMForCustomerAndVendorId = cpd.UOMForCustomerAndVendorId,
                    //                                                    UnitOfMeasureName = uomcv.UnitOfMeasureName,
                    //                                                    Price = cpd.Price,
                    //                                                    Taxable = cpd.Taxable,
                    //                                                    ApprovedStatus = cpd.ApprovedStatus,
                    //                                                    ApprovedBy = cpd.ApprovedBy,
                    //                                                    RejectReason = cpd.RejectReason ?? "",
                    //                                                    IsDeleted = cpd.IsDeleted,
                    //                                                    AddEditAction = cpd.AddEditAction,
                    //                                                }).ToList();
                    itemCodeViewModel.ItemTaxRatesDetailViewModels = (from itr in db.ItemTaxRatesDetail
                                                                      join vm in db.VendorMaster on itr.VendorId equals vm.Id into cc
                                                                      from venmstr in cc.DefaultIfEmpty()
                                                                      join a in db.TaxMaster on itr.TaxId equals a.TaxId into aa
                                                                      from tax in aa.DefaultIfEmpty()
                                                                      where itr.ItemCodeId == itemCodeViewModel.ItemCodeId
                                                                      orderby venmstr.VendorName, tax.TaxName
                                                                      select new ItemTaxRatesDetailViewModel
                                                                      {
                                                                          UniqueId = Guid.NewGuid(),
                                                                          Id = itr.Id,
                                                                          VendorId = itr.VendorId,
                                                                          VendorName = venmstr.VendorName,
                                                                          ItemCodeId = itr.ItemCodeId,
                                                                          TaxId = itr.TaxId,
                                                                          TaxName = tax.TaxName,
                                                                          TaxRatePercentage = itr.TaxRatePercentage,
                                                                          ApprovedStatus = itr.ApprovedStatus,
                                                                          ApprovedBy = itr.ApprovedBy,
                                                                          RejectReason = itr.RejectReason,
                                                                          AddEditAction = itr.AddEditAction,
                                                                      }).ToList();
                    itemCodeViewModel.ItemCodeHistoryViewModels = (from ich in db.ItemCodeHistory
                                                                   where ich.ItemCodeId == itemCodeViewModel.ItemCodeId
                                                                   orderby ich.EffectDate descending
                                                                   select new ItemCodeHistoryViewModel
                                                                   {
                                                                       Id = ich.Id,
                                                                       ItemCodeId = ich.ItemCodeId,
                                                                       EffectDate = ich.EffectDate,
                                                                       Action = ich.Action,
                                                                       ChangesMadeBy = ich.ChangesMadeBy,
                                                                       Notes = ich.Notes
                                                                   }).ToList();
                    itemCodeViewModel.ListOfStatus = (from s in db.Status
                                                      where s.Description != "Deleted"
                                                      orderby s.Description ascending
                                                      select new SelectListItem()
                                                      {
                                                          Text = s.Description,
                                                          Value = s.StatusID.ToString(),
                                                      }).ToList();
                    itemCodeViewModel.ListOfCategory = (from cat in db.ItemCategory
                                                        where cat.Status == (int)StatusEnum.Active
                                                        orderby cat.ItemCategoryName ascending
                                                        select new SelectListItem()
                                                        {
                                                            Text = cat.ItemCategoryName,
                                                            Value = cat.ItemCategoryId.ToString(),
                                                        }).ToList();
                    //itemCodeViewModel.ListOfItemClass = (from ic in db.ItemClass
                    //                                     where ic.Status == (int)StatusEnum.Active
                    //                                     && ic.ItemCategoryId == itemCodeViewModel.ItemCategoryId
                    //                                     orderby ic.ItemClassName ascending
                    //                                     select new SelectListItem()
                    //                                     {
                    //                                         Text = ic.ItemClassName,
                    //                                         Value = ic.ItemClassId.ToString(),
                    //                                     }).ToList();
                    itemCodeViewModel.ListOfItemClass = (from ic in db.ItemClass
                                                         where ic.Status == (int)StatusEnum.Active
                                                         orderby ic.ItemClassName ascending
                                                         select new SelectListItem()
                                                         {
                                                             Text = ic.ItemClassName,
                                                             Value = ic.ItemClassId.ToString(),
                                                         }).ToList();
                    itemCodeViewModel.ListOfEmployeeTitle = (from title in db.EmployeeTitle
                                                             where title.Status == (int)StatusEnum.Active
                                                             orderby title.EmployeeTitleName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = title.EmployeeTitleName,
                                                                 Value = title.EmployeeTitleName.ToString(),
                                                             }).ToList();
                    itemCodeViewModel.ListOfGLCodeIncome = (from title in db.EquipmentGLCode
                                                            join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                                            from atm in aa.DefaultIfEmpty()
                                                            where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Income
                                                            && title.Status == (int)StatusEnum.Active
                                                            orderby title.GLCode ascending
                                                            select new GlCodeSelectListItem()
                                                            {
                                                                GLCode = title.GLCode + " - " + title.GLName,
                                                                Id = title.EquipmentGLCodeId,
                                                                ParentId = title.ParentGLCodeId,
                                                                AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                                            }).ToList();
                    itemCodeViewModel.ListOfGLCodeExpense = (from title in db.EquipmentGLCode
                                                             join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                                             from atm in aa.DefaultIfEmpty()
                                                             where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Expense
                                                             && title.Status == (int)StatusEnum.Active
                                                             orderby title.GLCode ascending
                                                             select new GlCodeSelectListItem()
                                                             {
                                                                 GLCode = title.GLCode + " - " + title.GLName,
                                                                 Id = title.EquipmentGLCodeId,
                                                                 ParentId = title.ParentGLCodeId,
                                                                 AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                                             }).ToList();
                    itemCodeViewModel.ListOfGLCodeExpenseNonBillable = (from title in db.EquipmentGLCode
                                                                        join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                                                        from atm in aa.DefaultIfEmpty()
                                                                        where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Expense
                                                                        && title.Status == (int)StatusEnum.Active
                                                                        orderby title.GLCode ascending
                                                                        select new GlCodeSelectListItem()
                                                                        {
                                                                            GLCode = title.GLCode + " - " + title.GLName,
                                                                            Id = title.EquipmentGLCodeId,
                                                                            ParentId = title.ParentGLCodeId,
                                                                            AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                                                        }).ToList();
                    itemCodeViewModel.ListOfCategories = (from g in db.ItemCategory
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
                    itemCodeViewModel.ListOfStockedItems = yesNoList;
                    itemCodeViewModel.ListOfSerialNumber = yesNoList;

                    //itemCodeViewModel.MoreItems = (from a in db.ItemCode
                    //                               where a.Status != (int)StatusEnum.Deleted
                    //                               && a.ItemCodeId != itemCodeViewModel.ItemCodeId
                    //                               && a.ItemCodeName.ToLower() == itemCodeViewModel.ItemCodeName.ToLower()
                    //                               select new AddMoreItemViewModal()
                    //                               {
                    //                                   MId = a.ItemCodeId,
                    //                                   MItemCodeName = a.ItemCodeName,
                    //                                   MItemDescription = a.ItemDescription,
                    //                                   MItemCategoryId = a.ItemCategoryId.Value,
                    //                                   MItemClassId = a.ItemClassId,
                    //                                   MItemClassName = db.ItemClass.FirstOrDefault(r => r.ItemClassId == a.ItemClassId).ItemClassName,
                    //                                   MItemCategoryName = db.ItemCategory.FirstOrDefault(r => r.ItemCategoryId == a.ItemCategoryId).FullyQualifiedCategoryName,
                    //                                   //MItemCategoryName = GetRecursiveCategoryNames(a.ItemCategoryId.Value),
                    //                                   MStockedItems = a.StockedItems,
                    //                                   MIsCustomerRate = a.IsCustomerRate,
                    //                                   MIsTaxable = a.IsTaxable,
                    //                                   MGLCodeIdIncome = a.GLCodeIdIncome,
                    //                                   MGLCodeIdIncomeName = (from gl in db.EquipmentGLCode
                    //                                                          where gl.EquipmentGLCodeId == a.GLCodeIdIncome
                    //                                                          select gl.GLCode + " - " + gl.GLName).FirstOrDefault() ?? string.Empty,
                    //                                   MGLCodeIdExpenseName = (from gl in db.EquipmentGLCode
                    //                                                           where gl.EquipmentGLCodeId == a.GLCodeIdExpense
                    //                                                           select gl.GLCode + " - " + gl.GLName).FirstOrDefault() ?? string.Empty,
                    //                                   MGLCodeIdExpense = a.GLCodeIdExpense.Value,
                    //                                   MApprovedStatus = a.ApprovedStatus,
                    //                                   CreatedBy = (Guid)a.CreatedBy,
                    //                                   CreatedDate = a.CreatedDate,
                    //                                   UpdatedBy = a.UpdatedBy,
                    //                                   UpdatedDate = a.UpdatedDate,
                    //                                   Status = a.Status,
                    //                                   MSerialNumber = a.SerialNumber,
                    //                                   MItemDescriptionTitle = a.ItemDescription,
                    //                               }).ToList();

                    // Add JobTicketCategories (exclude Employee category from dropdown)
                    itemCodeViewModel.ListOfJobTicketCategories = (from jtc in db.JobTicketCategory
                                                                  where jtc.Name != "Employee"
                                                                  orderby jtc.Name ascending
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = jtc.Name,
                                                                      Value = jtc.Id.ToString(),
                                                                  }).ToList();

                    response.Data = itemCodeViewModel;

                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public static string GetRecursiveCategoryNames(long itemCategoryId)
        {
            using (var db = new RogueDbContext()) // Ensure you're using the correct context
            {
                // Fetch the category by ItemCategoryId
                var category = db.ItemCategory.FirstOrDefault(c => c.ItemCategoryId == itemCategoryId);

                // If the category is found
                if (category != null)
                {
                    // Base case: if the category has no parent, return just its name
                    if (category.ParentCategoryId == null)
                    {
                        return category.ItemCategoryName;
                    }

                    // Recursive case: Get the full name by adding the category's name to the parent's full name
                    var parentFullName = GetRecursiveCategoryNames(category.ParentCategoryId.Value);
                    return parentFullName + ":" + category.ItemCategoryName;
                }

                // If the category is not found, return an empty string or null
                return string.Empty;
            }
        }

        public ApiResponseModel GetItemPriceCostInfo(long priceCostInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemPriceCostInfoViewModel itemPriceCostInfo = (from pci in db.ItemPriceCostInfo
                                                                join a in db.VendorMaster on pci.VendorId equals a.Id into aa
                                                                from vm in aa.DefaultIfEmpty()
                                                                join c in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals c.Id into cc
                                                                from uomcv in cc.DefaultIfEmpty()
                                                                select new ItemPriceCostInfoViewModel
                                                                {
                                                                    PriceCostInfoId = pci.PriceCostInfoId,
                                                                    ItemCodeId = pci.ItemCodeId,
                                                                    VendorId = pci.VendorId,
                                                                    VendorName = vm.VendorName,
                                                                    Price = pci.Price,
                                                                    UOMforCustomerAndVendorId = pci.UOMforCustomerAndVendorId,
                                                                    UnitOfMeasureName = uomcv.UnitOfMeasureName,
                                                                    ApprovedStatus = pci.ApprovedStatus,
                                                                    ApprovedBy = pci.ApprovedBy,
                                                                    RejectReason = pci.RejectReason,
                                                                }).FirstOrDefault();
                if (itemPriceCostInfo != null)
                {
                    response.Message = CommonString.Success;
                    response.Data = itemPriceCostInfo;
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemPriceCostInfo - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItemPriceCostInfo {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel GetItemTaxRatesDetail(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemTaxRatesDetailViewModel itemTaxRatesDetailViewModel = (from trd in db.ItemTaxRatesDetail
                                                                           join a in db.VendorMaster on trd.VendorId equals a.Id into aa
                                                                           from vm in aa.DefaultIfEmpty()
                                                                           join b in db.TaxMaster on trd.TaxId equals b.TaxId into bb
                                                                           from tax in bb.DefaultIfEmpty()
                                                                           select new ItemTaxRatesDetailViewModel
                                                                           {
                                                                               Id = trd.Id,
                                                                               ItemCodeId = trd.ItemCodeId,
                                                                               VendorId = trd.VendorId,
                                                                               VendorName = vm.VendorName,
                                                                               TaxId = trd.TaxId,
                                                                               TaxName = tax.TaxName,
                                                                               TaxRatePercentage = trd.TaxRatePercentage,
                                                                               ApprovedStatus = trd.ApprovedStatus,
                                                                               ApprovedBy = trd.ApprovedBy,
                                                                               RejectReason = trd.RejectReason,
                                                                           }).FirstOrDefault();
                if (itemTaxRatesDetailViewModel != null)
                {
                    response.Message = CommonString.Success;
                    response.Data = itemTaxRatesDetailViewModel;
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemTaxRatesDetail - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItemTaxRatesDetail {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel SaveItemCode(ItemCodeViewModel request, string userid, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    #region New Code For Duplicate Title Not Attached In Item
                    //bool IsdupAttachItemToEmployeeTitle = false;
                    //if (request.ItemCodeId != Guid.Empty)
                    //    IsdupAttachItemToEmployeeTitle = db.ItemCode.Any(p => p.IsAttachItemToEmployeeTitle == true /*&& request.EmployeeTitleId != null && p.EmployeeTitleId == request.EmployeeTitleId && p.ItemCodeId != request.ItemCodeId */&& p.Status != (int)StatusEnum.Deleted);
                    //else
                    //    IsdupAttachItemToEmployeeTitle = db.ItemCode.Any(p => p.IsAttachItemToEmployeeTitle == true/* && request.EmployeeTitleId != null && p.EmployeeTitleId == request.EmployeeTitleId*/ && p.Status != (int)StatusEnum.Deleted);
                    //if (IsdupAttachItemToEmployeeTitle)
                    //{
                    //    response.Code = (int)HttpStatusCode.Forbidden;
                    //    response.Message = "This Employee Title is already attached to another item";
                    //    return response;
                    //}
                    #endregion

                    string actionForHistory = "";
                    ItemCode itemCode;
                    if (request.ItemCodeId != Guid.Empty)//Update
                    {
                        itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == request.ItemCodeId);
                        itemCode.UpdatedBy = request.UpdatedBy;
                        itemCode.UpdatedDate = request.UpdatedDate;
                        itemCode.ItemName = request.ItemName;
                        itemCode.ItemDescription = request.ItemDescription;
                        itemCode.ItemClassId = request.ItemClassId;
                        itemCode.ItemCodeName = request.ItemCodeName;
                        if (request.GLCodeIdExpenseNonBillable != Guid.Empty && request.GLCodeIdExpenseNonBillable != null)
                            itemCode.GLCodeIdExpenseNonBillable = request.GLCodeIdExpenseNonBillable;
                        if (request.GLCodeIdExpense != Guid.Empty && request.GLCodeIdExpense != null)
                            itemCode.GLCodeIdExpense = request.GLCodeIdExpense;
                        if (request.GLCodeIdIncome != Guid.Empty && request.GLCodeIdIncome != null)
                            itemCode.GLCodeIdIncome = request.GLCodeIdIncome;
                        if (request.ItemCategoryId != 0)
                            itemCode.ItemCategoryId = request.ItemCategoryId;
                        itemCode.JobTicketCategoryId = request.JobTicketCategoryId;
                        itemCode.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        itemCode.RequiredImageCount = request.RequiredImageCount;

                        db.Entry(itemCode).State = EntityState.Modified;

                        #region Delete PriceCostInfoDetails

                        var deletePriceCostInfoDetails = request.ItemPriceCostInfos.Where(s => s.Status == "Delete").Select(s => s.PriceCostInfoId);
                        var oldItemPriceostInfolist = db.ItemPriceCostInfo.Where(s => deletePriceCostInfoDetails.Any(a => a == s.PriceCostInfoId)).ToList();
                        db.ItemPriceCostInfo.RemoveRange(oldItemPriceostInfolist);

                        #endregion

                        #region Save & Update ItemPriceCostInfo
                        var itemPriceCostaddOrUpdate = request.ItemPriceCostInfos.Where(s => s.Status == "AddOrUpdate");
                        foreach (ItemPriceCostInfoViewModel item in itemPriceCostaddOrUpdate)
                        {
                            ItemPriceCostInfo itemPriceCostInfo = db.ItemPriceCostInfo.Where(p => p.PriceCostInfoId == item.PriceCostInfoId).FirstOrDefault();
                            if (itemPriceCostInfo != null)
                            {
                                itemPriceCostInfo.ApprovedStatus = item.ApprovedStatus;
                                itemPriceCostInfo.UpdatedDate = request.UpdatedDate;
                            }
                            else
                            {
                                itemPriceCostInfo = new ItemPriceCostInfo
                                {
                                    ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                                    CreatedDate = request.UpdatedDate
                                };
                                db.ItemPriceCostInfo.Add(itemPriceCostInfo);
                            }
                            itemPriceCostInfo.ItemCodeId = itemCode.ItemCodeId;
                            itemPriceCostInfo.VendorId = item.VendorId;
                            //itemPriceCostInfo.UnitOfMeasureId = item.UnitOfMeasureId;
                            itemPriceCostInfo.Price = item.Price;
                            itemPriceCostInfo.ApprovedBy = item.ApprovedBy;
                            itemPriceCostInfo.RejectReason = item.RejectReason;
                            itemPriceCostInfo.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                            itemPriceCostInfo.AddEditAction = item.AddEditAction;
                        }

                        #endregion


                        #region Delete Tax Rates Details
                        IQueryable<ItemTaxRatesDetail> oldItemTaxRatesDetailList = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == request.ItemCodeId);
                        List<Guid> newTaxDetailsIds = request.ItemTaxRatesDetailViewModels.Select(p => p.Id).ToList();
                        List<ItemTaxRatesDetail> deleteItemTaxRatesDetailList = oldItemTaxRatesDetailList.Where(p => !newTaxDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteItemTaxRatesDetailList != null && deleteItemTaxRatesDetailList.Count > 0)
                        {
                            db.ItemTaxRatesDetail.RemoveRange(deleteItemTaxRatesDetailList);
                        }
                        #endregion

                        #region Save & Update Item Tax Rates Detail

                        foreach (ItemTaxRatesDetailViewModel item in request.ItemTaxRatesDetailViewModels)
                        {
                            ItemTaxRatesDetail itemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.Id == item.Id).FirstOrDefault();
                            if (itemTaxRatesDetail != null)
                            {
                                itemTaxRatesDetail.ApprovedStatus = item.ApprovedStatus;
                                itemTaxRatesDetail.UpdatedDate = request.UpdatedDate;
                            }
                            else
                            {
                                itemTaxRatesDetail = new ItemTaxRatesDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                                    CreatedDate = request.UpdatedDate
                                };
                                db.ItemTaxRatesDetail.Add(itemTaxRatesDetail);
                            }
                            itemTaxRatesDetail.ItemCodeId = itemCode.ItemCodeId;
                            itemTaxRatesDetail.VendorId = item.VendorId;
                            itemTaxRatesDetail.TaxId = item.TaxId;
                            itemTaxRatesDetail.TaxRatePercentage = item.TaxRatePercentage;
                            itemTaxRatesDetail.ApprovedBy = item.ApprovedBy;
                            itemTaxRatesDetail.RejectReason = item.RejectReason;
                            itemTaxRatesDetail.AddEditAction = item.AddEditAction;
                        }
                        #endregion


                        #region Delete Customer Price
                        var DeletecustomerItemPriceCostInfos = request.CustomerItemPriceCostInfos.Where(s => s.Status == "Delete").Select(s => s.Id);
                        var deleteCustItemPriceCostInfoist = db.CustomerPriceSheetDetail.Where(s => DeletecustomerItemPriceCostInfos.Any(a => a == s.Id)).ToList();

                        if (deleteCustItemPriceCostInfoist != null && deleteCustItemPriceCostInfoist.Count > 0)
                        {
                            foreach (var item in deleteCustItemPriceCostInfoist)
                            {
                                item.IsDeleted = true;
                                db.SaveChanges();
                            }
                        }

                        #endregion

                        #region save & update Customer Price Update
                        var CustomerItemPriceCostInfoslist = request.CustomerItemPriceCostInfos.Where(s => s.Status == "AddOrUpdate").ToList();
                        foreach (CustomerPriceSheetDetailViewModel item in CustomerItemPriceCostInfoslist)
                        {
                            var custPriceSheetId = db.CustomerPriceSheet.Where(r => r.CustomerId == item.CustomerId).FirstOrDefault().CustomerPriceSheetId;

                            CustomerPriceSheetDetail itemPriceCostInfo = db.CustomerPriceSheetDetail.Where(p => p.Id == item.Id).FirstOrDefault();
                            if (itemPriceCostInfo != null)
                            {
                                itemPriceCostInfo.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                            }
                            else
                            {
                                itemPriceCostInfo = new CustomerPriceSheetDetail
                                {
                                    ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                                    CustomerPriceSheetId = custPriceSheetId
                                };
                                db.CustomerPriceSheetDetail.Add(itemPriceCostInfo);
                            }
                            itemPriceCostInfo.ItemCodeId = itemCode.ItemCodeId;
                            itemPriceCostInfo.ItemCategoryId = (long)itemCode.ItemCategoryId;
                            itemPriceCostInfo.ItemClassId = itemCode.ItemClassId;
                            itemPriceCostInfo.Taxable = item.Taxable;
                            itemPriceCostInfo.Price = item.Price;
                            itemPriceCostInfo.UOMForCustomerAndVendorId = item.UOMForCustomerAndVendorId;
                            itemPriceCostInfo.AddEditAction = item.AddEditAction;

                            _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.CustomerRateApproval, itemPriceCostInfo.Id.ToString(), itemPriceCostInfo.Id != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, itemPriceCostInfo.Id == Guid.Empty ? false : true);

                        }

                        #endregion

                        var itemsList = db.ItemCode.Where(p => p.ParentItemCodeId == request.ItemCodeId).ToList();
                        foreach (var item in itemsList)
                        {
                            item.ItemName = request.ItemName;
                            item.ItemDescription = request.ItemDescription;
                            item.GLCodeIdExpenseNonBillable = request.GLCodeIdExpenseNonBillable;
                            db.Entry(item).State = EntityState.Modified;
                        }
                        db.SaveChanges();
                        actionForHistory = CommonString.Edited;
                    }
                    else //Insert
                    {
                        itemCode = new ItemCode
                        {
                            ItemCodeId = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate
                        };
                        db.ItemCode.Add(itemCode);
                        actionForHistory = CommonString.Added;
                        itemCode.ItemCodeName = request.ItemCodeName;
                        itemCode.Status = request.Status;
                        itemCode.ItemDescription = request.ItemDescription;
                        itemCode.StockedItems = request.StockedItems;
                        itemCode.ItemClassId = request.ItemClassId;
                        itemCode.ItemCategoryId = request.ItemCategoryId;
                        itemCode.JobTicketCategoryId = request.JobTicketCategoryId;
                        itemCode.IsCustomerRate = request.IsCustomerRate;
                        itemCode.IsTaxable = request.IsTaxable;
                        itemCode.GLCodeIdIncome = request.GLCodeIdIncome;
                        itemCode.GLCodeIdExpense = request.GLCodeIdExpense;
                        itemCode.ApprovedBy = request.ApprovedBy;
                        itemCode.RejectReason = request.RejectReason;
                        itemCode.SerialNumber = request.SerialNumber;
                        itemCode.ApprovedStatus = request.ApprovedStatus == 0 ? (int)ApprovedStatusEnum.Pending : request.ApprovedStatus;
                        itemCode.Type = (int)Intuit.Ipp.Data.ItemTypeEnum.Service;
                        itemCode.ItemName = request.ItemName;
                        itemCode.GLCodeIdExpenseNonBillable = request.GLCodeIdExpenseNonBillable;
                        itemCode.ParentItemCodeId = request.ParentItemCodeId;
                        db.SaveChanges();
                        #region Inserting In Detail Table For Add Mode
                        List<ItemPriceCostInfo> itemPriceCostInfos = request.ItemPriceCostInfos.Select(p => new ItemPriceCostInfo
                        {
                            ItemCodeId = itemCode.ItemCodeId,
                            VendorId = p.VendorId,
                            ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                            // UnitOfMeasureId = p.UnitOfMeasureId,
                            UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                            Price = p.Price,
                            AddEditAction = p.AddEditAction,
                            CreatedDate = request.CreatedDate
                        }).ToList();
                        db.ItemPriceCostInfo.AddRange(itemPriceCostInfos);
                        List<ItemTaxRatesDetail> itemTaxRatesDetails = request.ItemTaxRatesDetailViewModels.Select(p => new ItemTaxRatesDetail
                        {
                            Id = Guid.NewGuid(),
                            ItemCodeId = itemCode.ItemCodeId,
                            VendorId = p.VendorId,
                            TaxId = p.TaxId,
                            TaxRatePercentage = p.TaxRatePercentage,
                            ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                            AddEditAction = p.AddEditAction,
                            CreatedDate = request.CreatedDate
                        }).ToList();
                        db.ItemTaxRatesDetail.AddRange(itemTaxRatesDetails);
                        #endregion

                        #region Customer Price Add

                        if (request.CustomerItemPriceCostInfos != null && request.CustomerItemPriceCostInfos.Count() > 0)
                        {
                            var custId = request.CustomerItemPriceCostInfos.FirstOrDefault().CustomerId;
                            var custPriceSheetId = db.CustomerPriceSheet.Where(r => r.CustomerId == custId).FirstOrDefault().CustomerPriceSheetId;

                            foreach (var p in request.CustomerItemPriceCostInfos)
                            {
                                CustomerPriceSheetDetail itemCustPriceCost = new CustomerPriceSheetDetail();

                                itemCustPriceCost.CustomerPriceSheetId = custPriceSheetId;
                                itemCustPriceCost.ItemCodeId = itemCode.ItemCodeId;
                                itemCustPriceCost.ItemCategoryId = (long)itemCode.ItemCategoryId;
                                itemCustPriceCost.ItemClassId = itemCode.ItemClassId;
                                itemCustPriceCost.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                                itemCustPriceCost.UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId;
                                itemCustPriceCost.Price = p.Price;
                                itemCustPriceCost.Taxable = p.Taxable;
                                itemCustPriceCost.AddEditAction = p.AddEditAction;

                                db.CustomerPriceSheetDetail.AddRange(itemCustPriceCost);
                                db.SaveChanges();

                                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.CustomerRateApproval, itemCustPriceCost.Id.ToString(), itemCustPriceCost.Id != Guid.Empty ? request.CreatedBy : request.CreatedBy, changesMadeBy, itemCustPriceCost.Id == Guid.Empty ? false : true);
                            }
                        }
                        #endregion

                    }

                    #region More Item Add / Update / Delete

                    //if (!string.IsNullOrEmpty(request.MItemCodeDeleteIds))
                    //{
                    //    foreach (var item in request.MItemCodeDeleteIds.Split(','))
                    //    {
                    //        var icode = db.ItemCode.FirstOrDefault(r => r.ItemCodeId == Guid.Parse(item));
                    //        if (icode != null)
                    //        {
                    //            itemCode.Status = (int)StatusEnum.Deleted;
                    //            db.Entry(itemCode).State = EntityState.Modified;
                    //            db.SaveChanges();
                    //        }
                    //    }
                    //}
                    //List<ItemCode> mitemCodeList = new List<ItemCode>();
                    //if (request.MoreItems != null && request.MoreItems.Count() > 0)
                    //{
                    //    foreach (var mitem in request.MoreItems)
                    //    {
                    //        string mactionForHistory = "";
                    //        ItemCode mitemCode;

                    //        if (mitem.MId != Guid.Empty)//Update
                    //        {
                    //            mitemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == mitem.MId);
                    //            mitemCode.UpdatedBy = Guid.Parse(userid);
                    //            mitemCode.UpdatedDate = DateTime.UtcNow;
                    //            db.Entry(mitemCode).State = EntityState.Modified;
                    //            mactionForHistory = CommonString.Edited;
                    //        }
                    //        else //Insert
                    //        {
                    //            mitemCode = new ItemCode
                    //            {
                    //                ItemCodeId = Guid.NewGuid(),
                    //                CreatedBy = Guid.Parse(userid),
                    //                CreatedDate = DateTime.UtcNow,
                    //            };
                    //            db.ItemCode.Add(mitemCode);
                    //            mactionForHistory = CommonString.Added;
                    //        }

                    //        mitemCode.ItemCodeName = mitem.MItemCodeName;
                    //        mitemCode.Status = mitem.Status;
                    //        mitemCode.ItemDescription = mitem.MItemDescription;
                    //        mitemCode.StockedItems = mitem.MStockedItems;
                    //        mitemCode.ItemClassId = mitem.MItemClassId;
                    //        mitemCode.ItemCategoryId = mitem.MItemCategoryId;
                    //        mitemCode.IsCustomerRate = mitem.MIsCustomerRate;
                    //        mitemCode.IsTaxable = mitem.MIsTaxable;
                    //        mitemCode.GLCodeIdIncome = mitem.MGLCodeIdIncome;
                    //        mitemCode.GLCodeIdExpense = mitem.MGLCodeIdExpense;
                    //        mitemCode.SerialNumber = mitem.MSerialNumber;
                    //        mitemCode.ApprovedStatus = mitem.MApprovedStatus == 0 ? (int)ApprovedStatusEnum.Pending : mitem.MApprovedStatus;
                    //        mitemCode.Type = (int)Intuit.Ipp.Data.ItemTypeEnum.Service;
                    //        db.SaveChanges();
                    //        mitemCodeList.Add(mitemCode);
                    //        #region Manage History

                    //        ItemCodeHistory mitemCodeHistory = new ItemCodeHistory
                    //        {
                    //            Id = Guid.NewGuid(),
                    //            ItemCodeId = mitemCode.ItemCodeId,
                    //            EffectDate = DateTime.UtcNow,
                    //            Action = mactionForHistory,
                    //            ChangesMadeBy = changesMadeBy,
                    //            Notes = "",
                    //        };
                    //        db.ItemCodeHistory.Add(mitemCodeHistory);
                    //        db.SaveChanges();
                    //        #endregion

                    //        _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ItemCodeApproval, mitemCode.ItemCodeId.ToString(), Guid.Parse(userid), changesMadeBy, mitem.MId == Guid.Empty ? false : true);
                    //    }
                    //}

                    #endregion

                    #region Manage History

                    ItemCodeHistory itemCodeHistory = new ItemCodeHistory
                    {
                        Id = Guid.NewGuid(),
                        ItemCodeId = itemCode.ItemCodeId,
                        EffectDate = request.UpdatedDate.HasValue ? request.UpdatedDate.Value : request.CreatedDate,
                        Action = actionForHistory,
                        ChangesMadeBy = changesMadeBy,
                        Notes = "",
                    };
                    db.ItemCodeHistory.Add(itemCodeHistory);

                    #endregion

                    db.SaveChanges();

                    transaction.Commit();
                    response.Message = $"Item Code {CommonString.SaveMsg}";
                    response.Data = itemCode.ItemCodeId;
                    ////bool IsSyncWithQuickbook = false;
                    ////string SyncItemCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCode")?.Value;
                    ////IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCode) ?
                    ////                        bool.Parse(SyncItemCode) : false;
                    ////if (IsSyncWithQuickbook)
                    ////{
                    ////    _quickbookRepository.SyncItemCodeWithQuickBooks(itemCode, request.MItemCodeDeleteIds, mitemCodeList);
                    ////}
                    //_backgroundJobClient.Enqueue(() => _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ItemCodeApproval, itemCode.ItemCodeId.ToString(), request.ItemCodeId != Guid.Empty ? request.UpdatedBy.Value: request.CreatedBy,changesMadeBy));
                    var userRoleMapping = (from urm in db.UserRoleMapping
                                           join r in db.Role on urm.RoleId equals r.RoleId
                                           where r.Status == (int)StatusEnum.Active
                                           where urm.UserId == Guid.Parse(userid)
                                           select new UserRoleMapingRoleIds
                                           {
                                               RoleId = urm.RoleId
                                           }).ToList();
                    var roleIds = userRoleMapping.Select(p => p.RoleId).ToList();
                    var rolePermissions = (from rpm in db.RolePermission
                                           join mi in db.MenuItem on rpm.MenuItemId equals mi.MenuItemId
                                           join mia in db.MenuItemAction on rpm.MenuItemActionId equals mia.MenuItemActionId
                                           join a in db.MenuItem on mi.ParentID equals a.MenuItemId into aa
                                           from pmi in aa.DefaultIfEmpty()
                                           where roleIds.Contains(rpm.RoleId) && mi.MenuItemController.ToLower() == "itemcodes" && mia.ActionName == "Approve/Reject"
                                           select new
                                           {
                                               isAccess = rpm.IsAccess,
                                           }).FirstOrDefault();
                    if (request.ItemCodeId == Guid.Empty && request.ApprovedStatus == (int)ApprovedStatusEnum.Approved && rolePermissions != null && rolePermissions.isAccess)
                    {
                        _CommonRepo.ApproveRecordDirectly(itemCode, CommonString.ItemCodeApproval, changesMadeBy, itemCode.ItemName, Guid.Parse(userid), true, false);
                    }
                    else
                    {
                        if (request.ItemCodeId == Guid.Empty && request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                        {
                            response.Code = (int)HttpStatusCode.Created;
                            response.Message = "Item created successfully but requires approval first.";
                        }
                        _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ItemCodeApproval, itemCode.ItemCodeId.ToString(), request.ItemCodeId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.ItemCodeId == Guid.Empty ? false : true);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ItemCodeRepo SaveItemCode - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Item Code  {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo SaveItemCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Item Code {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        // Vendor Portal -> Save Itemcode
        public ApiResponseModel VendorSaveItemCode(ItemCodeViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    string actionForHistory = "";
                    ItemCode itemCode;

                    //Insert
                    itemCode = new ItemCode
                    {
                        ItemCodeId = Guid.NewGuid(),
                        VendorCreatedBy = request.VendorCreatedBy,
                        CreatedDate = request.CreatedDate
                    };
                    db.ItemCode.Add(itemCode);
                    actionForHistory = CommonString.Added;

                    itemCode.ItemCodeName = request.ItemCodeName;
                    itemCode.Status = request.Status;
                    itemCode.ItemDescription = request.ItemDescription;
                    itemCode.StockedItems = request.StockedItems;
                    itemCode.ItemClassId = request.ItemClassId;
                    itemCode.ItemCategoryId = request.ItemCategoryId;
                    itemCode.IsCustomerRate = request.IsCustomerRate;
                    itemCode.GLCodeIdIncome = request.GLCodeIdIncome;
                    itemCode.GLCodeIdExpense = request.GLCodeIdExpense;
                    itemCode.ApprovedBy = request.ApprovedBy;
                    itemCode.RejectReason = request.RejectReason;
                    itemCode.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    db.SaveChanges();

                    if (request.ItemCodeId == Guid.Empty)//Insert
                    {
                        #region Inserting In Detail Table For Add Mode
                        List<ItemPriceCostInfo> itemPriceCostInfos = request.ItemPriceCostInfos.Select(p => new ItemPriceCostInfo
                        {
                            ItemCodeId = itemCode.ItemCodeId,
                            VendorId = (long)request.VendorCreatedBy, //p.VendorId,
                            ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                            UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                            Price = p.Price,
                        }).ToList();
                        db.ItemPriceCostInfo.AddRange(itemPriceCostInfos);
                        List<ItemTaxRatesDetail> itemTaxRatesDetails = request.ItemTaxRatesDetailViewModels.Select(p => new ItemTaxRatesDetail
                        {
                            Id = Guid.NewGuid(),
                            ItemCodeId = itemCode.ItemCodeId,
                            VendorId = (long)request.VendorCreatedBy, //p.VendorId,
                            TaxId = p.TaxId,
                            TaxRatePercentage = p.TaxRatePercentage,
                            ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                        }).ToList();
                        db.ItemTaxRatesDetail.AddRange(itemTaxRatesDetails);
                        #endregion
                    }

                    #region Manage History

                    ItemCodeHistory itemCodeHistory = new ItemCodeHistory
                    {
                        Id = Guid.NewGuid(),
                        ItemCodeId = itemCode.ItemCodeId,
                        EffectDate = DateTime.Now,
                        Action = actionForHistory,
                        ChangesMadeBy = changesMadeBy,
                        Notes = ""
                    };
                    db.ItemCodeHistory.Add(itemCodeHistory);

                    #endregion

                    db.SaveChanges();

                    transaction.Commit();
                    response.Message = $"Item Code {CommonString.SaveMsg}";
                    response.Data = itemCode.ItemCodeId;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ItemCodeRepo VendorSaveItemCode - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Item Code  {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo VendorSaveItemCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Item Code {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public bool IsDuplicateItemCodeName(string itemCode, Guid itemcodeId, string itemDescription)
        {
            try
            {
                bool Isdup = false;
                if (itemcodeId != Guid.Empty)
                    Isdup = db.ItemCode.Any(p => p.Status != (int)StatusEnum.Deleted && p.ItemCodeId != itemcodeId && (p.ItemCodeName.Trim() == itemCode.Trim() || p.ItemDescription.Trim() == itemDescription.Trim()));
                else
                    Isdup = db.ItemCode.Any(p => p.Status != (int)StatusEnum.Deleted && (p.ItemCodeName.Trim() == itemCode.Trim() || p.ItemDescription.Trim() == itemDescription.Trim()));
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo IsDuplicateItemCodeName - {ex}");
                return false;
            }
        }

        public bool IsDuplicateItemCodeNameDescribation(Guid itemcodeId, long itemCategoryId, string itemDescription)
        {
            try
            {
                var itemCategoryName = db.ItemCategory.Where(p => p.ItemCategoryId == itemCategoryId && p.Status != (int)StatusEnum.Deleted).FirstOrDefault();

                bool Isdup = false;
                if (itemcodeId != Guid.Empty)
                    Isdup = db.ItemCode.Any(p => p.Status != (int)StatusEnum.Deleted && p.ItemCodeId != itemcodeId && itemDescription == p.ItemDescription && itemCategoryName.ItemCategoryName == "Employee");
                else
                    Isdup = db.ItemCode.Any(p => p.Status != (int)StatusEnum.Deleted && itemDescription == p.ItemDescription && itemCategoryName.ItemCategoryName == "Employee");

                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo IsDuplicateItemCodeNameDescribation - {ex}");
                return false;
            }
        }

        public ItemCodeViewModel Add()
        {
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ItemCodeViewModel itemCodeViewModel = new ItemCodeViewModel
                {
                    ListOfStatus = (from s in db.Status
                                    where s.Description != "Deleted"
                                    orderby s.Description ascending
                                    select new SelectListItem()
                                    {
                                        Text = s.Description,
                                        Value = s.StatusID.ToString(),
                                    }).ToList(),
                    //ListOfCategory = (from cat in db.ItemCategory
                    //                  where cat.Status == (int)StatusEnum.Active
                    //                  orderby cat.ItemCategoryName ascending
                    //                  select new SelectListItem()
                    //                  {
                    //                      Text = cat.ItemCategoryName,
                    //                      Value = cat.ItemCategoryId.ToString(),
                    //                  }).ToList(),
                    ListOfItemClass = (from ic in db.ItemClass
                                       where ic.Status == (int)StatusEnum.Active
                                       orderby ic.ItemClassName ascending
                                       select new SelectListItem
                                       {
                                           Text = ic.ItemClassName,
                                           Value = ic.ItemClassId.ToString()
                                       }).ToList(),
                    ListOfCategories = (from g in db.ItemCategory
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
                                        }).ToList(),
                    ListOfEmployeeTitle = (from title in db.EmployeeTitle
                                           where title.Status == (int)StatusEnum.Active
                                           orderby title.EmployeeTitleName ascending
                                           select new SelectListItem()
                                           {
                                               Text = title.EmployeeTitleName,
                                               Value = title.EmployeeTitleName.ToString(),
                                           }).ToList(),

                    ListOfGLCodeIncome = (from title in db.EquipmentGLCode
                                          join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                          from atm in aa.DefaultIfEmpty()
                                          where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Income
                                          && title.Status == (int)StatusEnum.Active
                                          orderby title.GLCode ascending
                                          select new GlCodeSelectListItem()
                                          {
                                              GLCode = title.GLCode + " - " + title.GLName,
                                              Id = title.EquipmentGLCodeId,
                                              ParentId = title.ParentGLCodeId,
                                              AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                          }).ToList(),
                    ListOfGLCodeExpense = (from title in db.EquipmentGLCode
                                           join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                           from atm in aa.DefaultIfEmpty()
                                           where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Expense
                                           && title.Status == (int)StatusEnum.Active
                                           orderby title.GLCode ascending
                                           select new GlCodeSelectListItem()
                                           {
                                               GLCode = title.GLCode + " - " + title.GLName,
                                               Id = title.EquipmentGLCodeId,
                                               ParentId = title.ParentGLCodeId,
                                               AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                           }).ToList(),
                    ListOfGLCodeExpenseNonBillable = (from title in db.EquipmentGLCode
                                                      join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                                      from atm in aa.DefaultIfEmpty()
                                                      where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Expense
                                                      && title.Status == (int)StatusEnum.Active
                                                      orderby title.GLCode ascending
                                                      select new GlCodeSelectListItem()
                                                      {
                                                          GLCode = title.GLCode + " - " + title.GLName,
                                                          Id = title.EquipmentGLCodeId,
                                                          ParentId = title.ParentGLCodeId,
                                                          AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                                      }).ToList(),

                    ListOfStockedItems = yesNoList,
                    ListOfSerialNumber = yesNoList,
                    ListOfVendor = (from lu in db.VendorMaster
                                    where lu.Status == (int)StatusEnum.Active
                                    && lu.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    orderby lu.VendorName ascending
                                    select new SelectListItem()
                                    {
                                        Text = lu.VendorName,
                                        Value = lu.Id.ToString(),
                                    }).ToList()
                };

                // Add JobTicketCategories (exclude Employee category from dropdown)
                itemCodeViewModel.ListOfJobTicketCategories = (from jtc in db.JobTicketCategory
                                                              where jtc.Name != "Employee"
                                                              orderby jtc.Name ascending
                                                              select new SelectListItem()
                                                              {
                                                                  Text = jtc.Name,
                                                                  Value = jtc.Id.ToString(),
                                                              }).ToList();

                return itemCodeViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo Add - {ex}");
                return null;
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

                    ItemCode po = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.ItemCodeApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.ItemCodeName;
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
                ////                               && a.ID == adminUserId
                ////                              select new UserModel
                ////                              {
                ////                                  ID = a.ID,
                ////                                  FullName = a.FirstName + ' ' + a.LastName,
                ////                                  userRoles = (from ua in db.UserRoleMapping
                ////                                               join r in db.Role on ua.RoleId equals r.RoleId
                ////                                               where ua.UserId == adminUserId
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
                ////string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == request.Id);
                ////if (itemCode != null)
                ////{
                ////    itemCode.ApprovedStatus = request.ApprovedStatus;
                ////    itemCode.ApprovedBy = userRequiredInfo.FullName;
                ////    itemCode.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////    itemCode.UpdatedBy = userRequiredInfo.ID;
                ////    itemCode.UpdatedDate = DateTime.UtcNow;
                ////    db.Entry(itemCode).State = EntityState.Modified;

                ////    #region Approved /Reject Inner Detail

                ////    List<ItemPriceCostInfo> priceCostInfos = db.ItemPriceCostInfo.Where(p => p.ItemCodeId == itemCode.ItemCodeId).ToList();
                ////    if (priceCostInfos != null && priceCostInfos.Count > 0)
                ////    {
                ////        foreach (var priceCostInfo in priceCostInfos)
                ////        {
                ////            priceCostInfo.ApprovedStatus = request.ApprovedStatus;
                ////            priceCostInfo.ApprovedBy = userRequiredInfo.FullName;
                ////            priceCostInfo.RejectReason = request.RejectReason;
                ////            priceCostInfo.AddEditAction = 0;
                ////        }
                ////    }

                ////    List<ItemTaxRatesDetail> itemTaxRatesDetails = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == itemCode.ItemCodeId).ToList();
                ////    if (itemTaxRatesDetails != null && itemTaxRatesDetails.Count > 0)
                ////    {
                ////        foreach (var itemTaxRatesDetail in itemTaxRatesDetails)
                ////        {
                ////            itemTaxRatesDetail.ApprovedStatus = request.ApprovedStatus;
                ////            itemTaxRatesDetail.ApprovedBy = userRequiredInfo.FullName;
                ////            itemTaxRatesDetail.RejectReason = request.RejectReason;
                ////            itemTaxRatesDetail.AddEditAction = 0;
                ////        }
                ////    }

                ////    #endregion

                ////    #region Manage History Table - Inserting Record

                ////    ItemCodeHistory itemCodeHistory = new ItemCodeHistory()
                ////    {
                ////        Id = Guid.NewGuid(),
                ////        ItemCodeId = itemCode.ItemCodeId,
                ////        EffectDate = DateTime.Now,
                ////        Action = approvedStatusText,
                ////        ChangesMadeBy = userRequiredInfo.FullName,
                ////        Notes = string.Empty,
                ////    };
                ////    db.ItemCodeHistory.Add(itemCodeHistory);

                ////    #endregion

                ////    db.SaveChanges();
                ////    response.Message = $"Item Code status changed  to {approvedStatusText} successfully.";

                ////    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ItemCodes.html";
                ////    string readdata = File.ReadAllText(path);
                ////    var body = "";
                ////    string replaceReason = Regex.Replace(readdata, "@ItemCodes_Review", approvedStatusText);

                ////    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////    {
                ////        var approved = " The Item Code <b>" + itemCode.ItemCodeName + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////    }
                ////    else
                ////    {
                ////        string rejectReason = request.RejectReason;
                ////        var rejected = " The Item Code <b>" + itemCode.ItemCodeName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////    }

                ////    string subject = "Item Code Review";
                ////    var review = db.EmailNoticeRecipients.Where(p => p.Action == "ItemCodes").Select(p => p.Emails).FirstOrDefault();
                ////    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                ////    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////    //SendEmail(review, subject, body, "Rogue Energy Service");
                ////}
                ////else
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////}
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the Item Code";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel ChangePriceCostInfoApprovedStatus(ApproveRejectWithIdBigIntViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == adminUserId
                                              select new UserModel
                                              {
                                                  ID = a.ID,
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == adminUserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                //if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //{
                string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ItemPriceCostInfo itemPriceCostInfo = db.ItemPriceCostInfo.FirstOrDefault(p => p.PriceCostInfoId == request.Id);
                if (itemPriceCostInfo != null)
                {
                    ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == itemPriceCostInfo.ItemCodeId);

                    #region Update In ItemPriceCostInfo
                    itemPriceCostInfo.ApprovedStatus = request.ApprovedStatus;
                    itemPriceCostInfo.ApprovedBy = userRequiredInfo.FullName;
                    itemPriceCostInfo.RejectReason = request.RejectReason;
                    db.Entry(itemPriceCostInfo).State = EntityState.Modified;
                    #endregion

                    #region Update In ItemCode
                    itemCode.UpdatedBy = userRequiredInfo.ID;
                    itemCode.UpdatedDate = DateTime.UtcNow;
                    db.Entry(itemCode).State = EntityState.Modified;
                    #endregion

                    db.SaveChanges();
                    response.Message = $"Item Price Cost Info status changed to {approvedStatusText} successfully.";
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the Item Price Cost Info";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo ChangePriceCostInfoApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel ChangeItemTaxRatesDetailApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == adminUserId
                                              select new UserModel
                                              {
                                                  ID = a.ID,
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == adminUserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                //if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //{
                string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ItemTaxRatesDetail itemTaxRatesDetail = db.ItemTaxRatesDetail.FirstOrDefault(p => p.Id == request.Id);
                if (itemTaxRatesDetail != null)
                {
                    ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == itemTaxRatesDetail.ItemCodeId);

                    #region Update In ItemTaxRatesDetail
                    itemTaxRatesDetail.ApprovedStatus = request.ApprovedStatus;
                    itemTaxRatesDetail.ApprovedBy = userRequiredInfo.FullName;
                    itemTaxRatesDetail.RejectReason = request.RejectReason;
                    db.Entry(itemTaxRatesDetail).State = EntityState.Modified;
                    #endregion

                    #region Update In ItemCode 
                    itemCode.UpdatedBy = userRequiredInfo.ID;
                    itemCode.UpdatedDate = DateTime.UtcNow;
                    db.Entry(itemCode).State = EntityState.Modified;
                    #endregion

                    db.SaveChanges();
                    response.Message = $"Item Tax Rates Detail status changed to {approvedStatusText} successfully.";
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the Item Tax Rates Detail";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo ChangeItemTaxRatesDetailApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ItemDetailViewModel GetItemDetail(long VendorId, Guid itemCodeId)
        {
            try
            {
                ItemDetailViewModel itemDetailViewModel = (from ic in db.ItemCode
                                                           join pci in db.ItemPriceCostInfo
                                                               on ic.ItemCodeId equals pci.ItemCodeId into pciJoin
                                                           from pci in pciJoin.DefaultIfEmpty() // LEFT JOIN to avoid missing records
                                                           join GLIncome in db.EquipmentGLCode
                                                               on ic.GLCodeIdIncome equals GLIncome.EquipmentGLCodeId into GLCodeIncomeJoin
                                                           from GLIncome in GLCodeIncomeJoin.DefaultIfEmpty()
                                                           join GLCodeExpense in db.EquipmentGLCode
                                                               on ic.GLCodeIdExpense equals GLCodeExpense.EquipmentGLCodeId into GLCodeExpenseJoin
                                                           from GLCodeExpense in GLCodeExpenseJoin.DefaultIfEmpty()
                                                           where ic.Status != (int)StatusEnum.Deleted
                                                           && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           && (pci == null || pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved) // Handle NULL values
                                                           && (pci == null || pci.VendorId == VendorId) // Ensure Vendor-specific data
                                                           && ic.ItemCodeId == itemCodeId
                                                           select new ItemDetailViewModel()
                                                           {
                                                               ItemName = ic.ItemName,
                                                               ItemDescription = ic.ItemDescription,
                                                               GLCodeIncome = GLIncome != null ? $"{GLIncome.GLCode} - {GLIncome.GLName}" : "",
                                                               GLCodeExpense = GLCodeExpense != null ? $"{GLCodeExpense.GLCode} - {GLCodeExpense.GLName}" : ""
                                                           }).FirstOrDefault();
                if (itemDetailViewModel != null)
                {
                    itemDetailViewModel.DisplyItemTaxDetails = (from itd in db.ItemTaxRatesDetail
                                                                join itm in db.ItemCode on itd.ItemCodeId equals itm.ItemCodeId
                                                                join tm in db.TaxMaster on itd.TaxId equals tm.TaxId
                                                                where itd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                && itm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                && itm.Status == (int)StatusEnum.Active
                                                                && itd.ItemCodeId == itemCodeId
                                                                && itd.VendorId == VendorId
                                                                orderby tm.TaxName
                                                                select new DisplyItemTaxDetail
                                                                {
                                                                    TaxId = tm.TaxId,
                                                                    TaxName = tm.TaxName,
                                                                    TaxPercentage = itd.TaxRatePercentage
                                                                }).ToList();
                    itemDetailViewModel.DisplyItemPriceDetails = (from pci in db.ItemPriceCostInfo
                                                                  join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                                                                  join a in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals a.Id into aa
                                                                  from uomcv in aa.DefaultIfEmpty()
                                                                      //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                                  where pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                  && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                  && ic.Status == (int)StatusEnum.Active
                                                                  && pci.ItemCodeId == itemCodeId
                                                                  && pci.VendorId == VendorId
                                                                  orderby uomcv.UnitOfMeasureName
                                                                  select new DisplyItemPriceDetail
                                                                  {
                                                                      UnitOfMeasureId = pci.UOMforCustomerAndVendorId,
                                                                      Price = pci.Price,
                                                                      UnitOfMeasureName = uomcv.UnitOfMeasureName
                                                                  }).ToList();
                    if (itemDetailViewModel.DisplyItemTaxDetails.Count() > 0)
                    {
                        itemDetailViewModel.IsTaxApply = true;
                    }
                    else
                    {
                        itemDetailViewModel.IsTaxApply = false;
                    }
                }
                return itemDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemDetailNew - {ex}");
                return null;
            }
        }

        public ItemPriceCostInfoViewModel AddItemPriceCostInfo(long? vendorId)
        {
            try
            {
                ItemPriceCostInfoViewModel itemCodeViewModel = new ItemPriceCostInfoViewModel
                {
                    ListOfVendor = (from p in db.VendorMaster
                                    where p.Status == (int)StatusEnum.Active
                                    && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    orderby p.VendorName
                                    select new SelectListItem()
                                    {
                                        Text = p.VendorName,
                                        Value = p.Id.ToString(),
                                    }).ToList(),
                };
                if (vendorId.HasValue)
                {
                    itemCodeViewModel.ListOfUOMForCustomerAndVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                                       where uomcv.Status == (int)StatusEnum.Active
                                                                           && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                           && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                                           && (uomcv.VendorId == vendorId.Value || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                                                       orderby uomcv.CreatedDate
                                                                       select new SelectListItem()
                                                                       {
                                                                           Text = uomcv.UnitOfMeasureName,
                                                                           Value = uomcv.Id.ToString(),
                                                                       }).ToList();

                }
                return itemCodeViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo AddItemPriceCostInfo - {ex}");
                return null;
            }
        }

        public ItemTaxRatesDetailViewModel AddItemTaxRateDetail()
        {
            try
            {
                ItemTaxRatesDetailViewModel itemTaxRatesDetailViewModel = new ItemTaxRatesDetailViewModel
                {
                    ListOfVendor = (from p in db.VendorMaster
                                    where p.Status == (int)StatusEnum.Active
                                    && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    orderby p.VendorName
                                    select new SelectListItem()
                                    {
                                        Text = p.VendorName,
                                        Value = p.Id.ToString(),
                                    }).ToList(),
                    ListOfTax = (from p in db.TaxMaster
                                 where p.Status == (int)StatusEnum.Active
                                 orderby p.TaxName
                                 select new SelectListItem()
                                 {
                                     Text = p.TaxName,
                                     Value = p.TaxId.ToString(),
                                 }).ToList()
                };
                return itemTaxRatesDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo AddItemTaxRateDetail - {ex}");
                return null;
            }
        }

        public ApiResponseModel DeleteItemCode(Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    int usedCount = 0;
                    string message = "";
                    usedCount = db.PurchaseOrderDetail.Count(p => p.ItemCodeId == itemCodeId);
                    if (usedCount > 0)
                    {
                        message = "Purchase Order's Item Detail";
                    }
                    ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == itemCodeId && p.Status != (int)StatusEnum.Deleted);
                    if (itemCode == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        return response;
                    }
                    else
                    {
                        if (itemCode.IsCustomerRate)
                        {
                            if (usedCount <= 0)
                            {
                                usedCount = db.CustomerPriceSheetDetail.Count(p => p.ItemCodeId == itemCodeId && p.IsDeleted == false); //new Code
                            }
                            if (usedCount > 0)
                                message = "Customer Pricesheet Rate";
                        }
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete Item Code because it is already in use {message}.";
                        return response;
                    }
                    if (itemCode != null)
                    {
                        itemCode.Status = (int)StatusEnum.Deleted;
                        db.Entry(itemCode).State = EntityState.Modified;
                        db.SaveChanges();
                        bool IsSyncWithQuickbook = false;
                        string SyncItemCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCode")?.Value;
                        IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCode) ?
                                                bool.Parse(SyncItemCode) : false;
                        if (IsSyncWithQuickbook)
                        {
                            _quickbookRepository.DeleteQuickBookItem(itemCode.QuickBookId);
                        }
                        response.Message = $"Item Code {CommonString.DeleteMsg}";
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ItemCodeRepo DeleteItemCode - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Item Code {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo DeleteItemCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Item Code {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel AllDelete(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            bool IsSyncWithQuickbook = false;
            string SyncItemCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCode")?.Value;
            IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCode) ?
                                    bool.Parse(SyncItemCode) : false;
            foreach (var itemCodeId in ids)
            {
                try
                {
                    using IDbContextTransaction transaction = db.Database.BeginTransaction();
                    try
                    {
                        int usedCount = 0;
                        string message = "";
                        usedCount = db.PurchaseOrderDetail.Count(p => p.ItemCodeId == itemCodeId);
                        if (usedCount > 0)
                        {
                            message = "Purchase Order's Item Detail";
                        }
                        ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == itemCodeId && p.Status != (int)StatusEnum.Deleted);
                        if (itemCode == null)
                        {
                            response.Code = (int)HttpStatusCode.NotFound;
                            response.Message = CommonString.NoRecordFound;
                            return response;
                        }
                        else
                        {
                            if (itemCode.IsCustomerRate)
                            {
                                if (usedCount <= 0)
                                {
                                    usedCount = db.CustomerPriceSheetDetail.Count(p => p.ItemCodeId == itemCodeId && p.IsDeleted == false); //new Code
                                }
                                if (usedCount > 0)
                                    message = "Customer Pricesheet Rate";
                            }
                        }
                        if (usedCount > 0)
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = $"Can not delete Item Code because it is already in use {message}.";
                            return response;
                        }
                        if (itemCode != null)
                        {
                            itemCode.Status = (int)StatusEnum.Deleted;
                            db.Entry(itemCode).State = EntityState.Modified;
                            db.SaveChanges();

                            if (IsSyncWithQuickbook)
                            {
                                _quickbookRepository.DeleteQuickBookItem(itemCode.QuickBookId);
                            }

                        }
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        _logger.LogError($"ItemCodeRepo AllDelete - {ex}");
                        response.Code = (int)HttpStatusCode.InternalServerError;
                        response.Message = $"Item Code {CommonString.DeleteFailedMsg}";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ItemCodeRepo AllDelete - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Item Code {CommonString.DeleteFailedMsg}";
                }
            }
            if (string.IsNullOrEmpty(response.Message))
            {
                response.Message = $"Item Code {CommonString.DeleteMsg}";
            }

            return response;
        }

        public ApiResponseModel DeleteCheckItemCode(Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    int usedCount = 0;
                    string message = "";
                    usedCount = db.PurchaseOrderDetail.Count(p => p.ItemCodeId == itemCodeId);
                    if (usedCount > 0)
                    {
                        message = "Purchase Order's Item Detail";
                    }
                    ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == itemCodeId && p.Status != (int)StatusEnum.Deleted);
                    if (itemCode == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        return response;
                    }
                    else
                    {
                        if (itemCode.IsCustomerRate)
                        {
                            if (usedCount <= 0)
                            {
                                usedCount = db.CustomerPriceSheetDetail.Count(p => p.ItemCodeId == itemCodeId && p.IsDeleted == false); //new Code
                            }
                            if (usedCount > 0)
                                message = "Customer Pricesheet Rate";
                        }
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete Item Code because it is already in use {message}.";
                        return response;
                    }
                    if (itemCode != null)
                    {
                        response.Data = itemCode.ItemCodeId;
                        response.Message = $"Item Code {CommonString.DeleteMsg}";
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ItemCodeRepo DeleteCheckItemCode - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Item Code {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo DeleteCheckItemCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Item Code {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel FillItemCode(long itemClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfItemCode = new List<SelectListItem>();
                listOfItemCode = (from itm in db.ItemCode
                                  where itm.Status == (int)StatusEnum.Active
                                  && itm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                  && itm.ItemClassId == itemClassId
                                  orderby itm.ItemName
                                  select new SelectListItem()
                                  {
                                      Text = itm.ItemName,
                                      Value = itm.ItemCodeId.ToString(),
                                  }).Distinct().ToList();
                if (listOfItemCode == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfItemCode;
                    response.Message = "FillItemCode Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo FillItemCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillItemCode failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel GetPrice(long vendorId, Guid itemCodeId, Guid unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            ProjectQuoteUOMTypeModel pqUOMTypeModel = new ProjectQuoteUOMTypeModel();
            try
            {
                string UOMType = string.Empty;
                if (unitOfMeasureId != Guid.Empty)
                {
                    UOMType = (from uomcv in db.UOMforCustomerAndVendor
                               join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId
                               where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.Id == unitOfMeasureId
                               select uomt.MeasureTypeName).FirstOrDefault();
                }
                var itemPrice = (from ic in db.ItemCode
                                 join ipi in db.ItemPriceCostInfo on ic.ItemCodeId equals ipi.ItemCodeId
                                 where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                       && ic.Status == (int)StatusEnum.Active
                                       && ipi.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                       && ipi.VendorId == vendorId && ipi.ItemCodeId == itemCodeId && ipi.UOMforCustomerAndVendorId == unitOfMeasureId
                                 select ipi.Price).FirstOrDefault();

                pqUOMTypeModel.UnitPrice = itemPrice;
                pqUOMTypeModel.UOMType = UOMType;
                response.Data = pqUOMTypeModel;
                response.Message = "GetPrice Success.";
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetPrice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetPrice failed.";
                pqUOMTypeModel.UnitPrice = 0;
                pqUOMTypeModel.UOMType = string.Empty;
                response.Data = pqUOMTypeModel;
            }
            return response;
        }

        public ApiResponseModel GetVendorUnitList(Guid itemCodeId, long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<VendorItemDetailListViewModel> itemPriceCostInfos = (from pci in db.ItemPriceCostInfo
                                                                          join uomCV in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals uomCV.Id
                                                                          where pci.ItemCodeId == itemCodeId && pci.VendorId == vendorId
                                                                          orderby uomCV.UnitOfMeasureName
                                                                          select new VendorItemDetailListViewModel
                                                                          {
                                                                              PriceCostInfoId = pci.PriceCostInfoId,
                                                                              Price = pci.Price,
                                                                              UnitOfMeasureName = uomCV.UnitOfMeasureName,
                                                                              ApprovedStatus = pci.ApprovedStatus,
                                                                              ApprovedBy = pci.ApprovedBy,
                                                                              RejectReason = pci.RejectReason,
                                                                          }).ToList();
                if (itemPriceCostInfos != null && itemPriceCostInfos.Count > 0)
                {
                    response.Data = itemPriceCostInfos;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetVendorUnitList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetVendorItemTaxesList(Guid itemCodeId, long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<VendorItemTaxDetailListViewModel> vendorItemDetailListViewModel = (from itrd in db.ItemTaxRatesDetail
                                                                                        join tm in db.TaxMaster on itrd.TaxId equals tm.TaxId
                                                                                        where itrd.ItemCodeId == itemCodeId && itrd.VendorId == vendorId
                                                                                        orderby tm.TaxName
                                                                                        select new VendorItemTaxDetailListViewModel
                                                                                        {
                                                                                            Id = itrd.Id,
                                                                                            TaxName = tm.TaxName,
                                                                                            TaxRatePercentage = itrd.TaxRatePercentage,
                                                                                            ApprovedStatus = itrd.ApprovedStatus,
                                                                                            ApprovedBy = itrd.ApprovedBy,
                                                                                            RejectReason = itrd.RejectReason
                                                                                        }).ToList();
                if (vendorItemDetailListViewModel != null && vendorItemDetailListViewModel.Count > 0)
                {
                    response.Data = vendorItemDetailListViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemTaxesList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        //GetUnitForVendor
        public ApiResponseModel GetUnitForVendor(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfUnit = new List<SelectListItem>();
                listOfUnit = (from uomcv in db.UOMforCustomerAndVendor
                              where uomcv.Status == (int)StatusEnum.Active
                                  && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                  && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                  && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                              orderby uomcv.CreatedDate
                              select new SelectListItem()
                              {
                                  Text = uomcv.UnitOfMeasureName,
                                  Value = uomcv.Id.ToString(),
                              }).ToList();
                if (listOfUnit == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfUnit;
                    response.Message = "GetUnitForVendor Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetUnitForVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUnitForVendor failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        //GetUnitForCustomer
        public ApiResponseModel GetUnitForCustomer(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfUnit = new List<SelectListItem>();
                listOfUnit = (from uomcv in db.UOMforCustomerAndVendor
                              where uomcv.Status == (int)StatusEnum.Active
                                  && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                  && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                  && (uomcv.CustomerId == customerId || uomcv.CustomerId == null)
                              orderby uomcv.CreatedDate
                              select new SelectListItem()
                              {
                                  Text = uomcv.UnitOfMeasureName,
                                  Value = uomcv.Id.ToString(),
                              }).ToList();
                if (listOfUnit == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfUnit;
                    response.Message = "GetUnitForCustomer Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetUnitForCustomer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUnitForCustomer failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel DeletePriceCostInfo(long id, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    ItemPriceCostInfo itemPriceCostInfo = db.ItemPriceCostInfo.FirstOrDefault(p => p.PriceCostInfoId == id);
                    if (itemPriceCostInfo == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        return response;
                    }
                    else
                    {
                        db.ItemPriceCostInfo.Remove(itemPriceCostInfo);
                        db.SaveChanges();
                    }
                    response.Message = $"Item Price Cost info {CommonString.DeleteMsg}";
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ItemCodeRepo DeletePriceCostInfo - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Item Price Cost info {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo DeletePriceCostInfo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Item Code {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel ViewHistoryDetail(Guid historyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DateTime effectDate = db.ItemCodeHistory.FirstOrDefault(p => p.Id == historyId).EffectDate;
                HistoryDetailListViewModel historyDetailListViewModel = new HistoryDetailListViewModel();
                List<_AuditItemCode> auditItemCodeList = db._AuditItemCode.Where(p => p.UpdatedDate == effectDate).Take(2).ToList();
                if (auditItemCodeList != null && auditItemCodeList.Count > 0)
                {
                    _AuditItemCode oldHistory = auditItemCodeList.Where(p => p.Flag == "OLD").FirstOrDefault();
                    _AuditItemCode newHistory = auditItemCodeList.Where(p => p.Flag == "NEW").FirstOrDefault();

                    HistoryDetailViewModel historyDetail;
                    if (oldHistory.ItemCategoryId != newHistory.ItemCategoryId)
                    {
                        string oldCategory = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == oldHistory.ItemCategoryId)?.ItemCategoryName;
                        string newCategory = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == newHistory.ItemCategoryId)?.ItemCategoryName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Item Category";
                        historyDetail.OldValue = oldCategory;
                        historyDetail.NewValue = newCategory;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.ItemClassId != newHistory.ItemClassId)
                    {
                        string oldItemClassName = db.ItemClass.FirstOrDefault(p => p.ItemClassId == oldHistory.ItemClassId)?.ItemClassName;
                        string newItemClassName = db.ItemClass.FirstOrDefault(p => p.ItemClassId == newHistory.ItemClassId)?.ItemClassName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Item Class";
                        historyDetail.OldValue = oldItemClassName;
                        historyDetail.NewValue = newItemClassName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.ItemCodeName != newHistory.ItemCodeName)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Item Code";
                        historyDetail.OldValue = oldHistory.ItemCodeName;
                        historyDetail.NewValue = newHistory.ItemCodeName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.ItemDescription != newHistory.ItemDescription)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Item Description";
                        historyDetail.OldValue = oldHistory.ItemDescription;
                        historyDetail.NewValue = newHistory.ItemDescription;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }

                    if (oldHistory.Status != newHistory.Status)
                    {
                        string oldStatus = db.Status.FirstOrDefault(p => p.StatusID == oldHistory.Status)?.Description;
                        string newStatus = db.Status.FirstOrDefault(p => p.StatusID == newHistory.Status)?.Description;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Status";
                        historyDetail.OldValue = oldStatus;
                        historyDetail.NewValue = newStatus;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }

                    if (oldHistory.StockedItems != newHistory.StockedItems)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Stocked Item";
                        historyDetail.OldValue = oldHistory.StockedItems;
                        historyDetail.NewValue = newHistory.StockedItems;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }

                    if (oldHistory.SerialNumber != newHistory.SerialNumber)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Serial Number";
                        historyDetail.OldValue = oldHistory.SerialNumber;
                        historyDetail.NewValue = newHistory.SerialNumber;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.IsCustomerRate != newHistory.IsCustomerRate)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Attach To Customer Rate";
                        historyDetail.OldValue = oldHistory.IsCustomerRate == true ? "Yes" : "No";
                        historyDetail.NewValue = newHistory.IsCustomerRate == true ? "Yes" : "No";
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.GLCodeIdIncome != newHistory.GLCodeIdIncome)
                    {
                        EquipmentGLCode oldGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == oldHistory.GLCodeIdIncome);
                        EquipmentGLCode newGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == newHistory.GLCodeIdIncome);
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "GLCode Income";
                        historyDetail.OldValue = oldGLCode.GLCode + " - " + oldGLCode.GLName;
                        historyDetail.NewValue = newGLCode.GLCode + " - " + newGLCode.GLName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.GLCodeIdExpense != newHistory.GLCodeIdExpense)
                    {
                        EquipmentGLCode oldGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == oldHistory.GLCodeIdExpense);
                        EquipmentGLCode newGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == newHistory.GLCodeIdExpense);
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "GLCode Expense";
                        historyDetail.OldValue = oldGLCode.GLCode + " - " + oldGLCode.GLName;
                        historyDetail.NewValue = newGLCode.GLCode + " - " + newGLCode.GLName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.IsTaxable != newHistory.IsTaxable)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Is Taxable";
                        historyDetail.OldValue = oldHistory.IsTaxable == true ? "Yes" : "No";
                        historyDetail.NewValue = newHistory.IsTaxable == true ? "Yes" : "No";
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                }

                List<ItemPriceCostInfo_Audit> auditPriceCostInfoList = new List<ItemPriceCostInfo_Audit>();
                List<ItemTaxRatesDetail_Audit> auditItemTaxRateList = new List<ItemTaxRatesDetail_Audit>();
                db.LoadStoredProc("dbo.SP_GetItemCodeHistroyDetail")
                    .WithSqlParam("@historyId", historyId)
                   .ExecuteStoredProc((handler) =>
                   {
                       auditPriceCostInfoList = handler.ReadToList<ItemPriceCostInfo_Audit>().ToList();
                       handler.NextResult();
                       auditItemTaxRateList = handler.ReadToList<ItemTaxRatesDetail_Audit>().ToList();
                   });

                if (auditPriceCostInfoList != null && auditPriceCostInfoList.Count > 0)
                {
                    var auditPriceCostInfoGroupList = from element in auditPriceCostInfoList
                                                      group element by element.Id
                                                       into groups
                                                      select groups.OrderByDescending(p => p.UpdatedDate).ToList();
                    foreach (var item in auditPriceCostInfoGroupList)
                    {
                        ItemPriceCostInfo_Audit newPriceCostInfHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
                        ItemPriceCostInfo_Audit oldPriceCostInfoHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
                        HistoryDetailViewModel historyDetailPriceCostInfo;
                        if (oldPriceCostInfoHistory == null && newPriceCostInfHistory != null)
                        {
                            string vendor = db.VendorMaster.FirstOrDefault(p => p.Id == newPriceCostInfHistory.VendorId)?.VendorName;
                            string vendorUOM = (from uomcv in db.UOMforCustomerAndVendor
                                                    //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                where uomcv.Id == newPriceCostInfHistory.UOMforCustomerAndVendorId
                                                select uomcv.UnitOfMeasureName).FirstOrDefault();
                            historyDetailPriceCostInfo = new HistoryDetailViewModel();
                            historyDetailPriceCostInfo.ColumnName = "Price Cost Info <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
                            historyDetailPriceCostInfo.OldValue = string.Empty;
                            historyDetailPriceCostInfo.NewValue = "Vendor: " + vendor + " | " + "UOM: " + vendorUOM + " | " + "Price: " + newPriceCostInfHistory.Price;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailPriceCostInfo);
                        }
                        else if (oldPriceCostInfoHistory != null && newPriceCostInfHistory == null)
                        {
                            string newVendor = db.VendorMaster.FirstOrDefault(p => p.Id == oldPriceCostInfoHistory.VendorId)?.VendorName;
                            string newVendorUOM = (from uomcv in db.UOMforCustomerAndVendor
                                                       //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                   where uomcv.Id == oldPriceCostInfoHistory.UOMforCustomerAndVendorId
                                                   select uomcv.UnitOfMeasureName).FirstOrDefault();
                            historyDetailPriceCostInfo = new HistoryDetailViewModel();
                            historyDetailPriceCostInfo.ColumnName = "Price Cost Info <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
                            historyDetailPriceCostInfo.OldValue = "Vendor: " + newVendor + " | " + "UOM: " + newVendorUOM + " | " + "Price: " + oldPriceCostInfoHistory.Price;
                            historyDetailPriceCostInfo.NewValue = string.Empty;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailPriceCostInfo);
                        }
                        else if (oldPriceCostInfoHistory != null && newPriceCostInfHistory != null)
                        {
                            string oldVendor = db.VendorMaster.FirstOrDefault(p => p.Id == oldPriceCostInfoHistory.VendorId)?.VendorName;
                            string oldVendorUOM = (from uomcv in db.UOMforCustomerAndVendor
                                                       //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                   where uomcv.Id == oldPriceCostInfoHistory.UOMforCustomerAndVendorId
                                                   select uomcv.UnitOfMeasureName).FirstOrDefault();
                            string newVendor = db.VendorMaster.FirstOrDefault(p => p.Id == newPriceCostInfHistory.VendorId)?.VendorName;
                            string newVendorUOM = (from uomcv in db.UOMforCustomerAndVendor
                                                       //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                   where uomcv.Id == newPriceCostInfHistory.UOMforCustomerAndVendorId
                                                   select uomcv.UnitOfMeasureName).FirstOrDefault();
                            if (oldVendor != newVendor || oldVendorUOM != newVendorUOM || oldPriceCostInfoHistory.Price != newPriceCostInfHistory.Price)
                            {
                                historyDetailPriceCostInfo = new HistoryDetailViewModel();
                                historyDetailPriceCostInfo.ColumnName = "Price Cost Info <img src='/images/modified.png' class='img-fluid' style='height: 21px;'>";
                                historyDetailPriceCostInfo.OldValue = "Vendor: " + oldVendor + " | " + "UOM: " + oldVendorUOM + " | " + "Price: " + oldPriceCostInfoHistory.Price;
                                historyDetailPriceCostInfo.NewValue = "Vendor: " + newVendor + " | " + "UOM: " + newVendorUOM + " | " + "Price: " + newPriceCostInfHistory.Price;
                                historyDetailListViewModel.HistoryDetails.Add(historyDetailPriceCostInfo);
                            }
                        }
                    }
                }

                if (auditItemTaxRateList != null && auditItemTaxRateList.Count > 0)
                {
                    var auditItemTaxRateGroupList = from element in auditItemTaxRateList
                                                    group element by element.AuditId
                                                   into groups
                                                    select groups.OrderByDescending(p => p.UpdatedDate).ToList();
                    foreach (var item in auditItemTaxRateGroupList)
                    {
                        ItemTaxRatesDetail_Audit newItemTaxRateHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
                        ItemTaxRatesDetail_Audit oldItemTaxRateHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
                        HistoryDetailViewModel historyDetailItemtaxRate;
                        if (oldItemTaxRateHistory == null && newItemTaxRateHistory != null)
                        {
                            string vendor = db.VendorMaster.FirstOrDefault(p => p.Id == newItemTaxRateHistory.VendorId)?.VendorName;
                            string taxName = db.TaxMaster.FirstOrDefault(p => p.TaxId == newItemTaxRateHistory.TaxId)?.TaxName;
                            historyDetailItemtaxRate = new HistoryDetailViewModel();
                            historyDetailItemtaxRate.ColumnName = "Vendor Tax & additional rates <img src='/images/new.png' class='img-fluid' style='height:21px;'>";
                            historyDetailItemtaxRate.OldValue = string.Empty;
                            historyDetailItemtaxRate.NewValue = "Vendor: " + vendor + " | " + "Tax: " + taxName + " | " + "Tax Percentage: " + newItemTaxRateHistory.TaxRatePercentage;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailItemtaxRate);
                        }
                        else if (oldItemTaxRateHistory != null && newItemTaxRateHistory == null)
                        {
                            string oldVendor = db.VendorMaster.FirstOrDefault(p => p.Id == oldItemTaxRateHistory.VendorId)?.VendorName;
                            string oldTaxName = db.TaxMaster.FirstOrDefault(p => p.TaxId == oldItemTaxRateHistory.TaxId)?.TaxName;
                            historyDetailItemtaxRate = new HistoryDetailViewModel();
                            historyDetailItemtaxRate.ColumnName = "Vendor Tax & additional rates <img src='/images/old.png' class='img-fluid' style='height:21px;'>";
                            historyDetailItemtaxRate.OldValue = "Vendor: " + oldVendor + " | " + "Tax: " + oldTaxName + " | " + "Tax Percentage: " + oldItemTaxRateHistory.TaxRatePercentage;
                            historyDetailItemtaxRate.NewValue = string.Empty;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailItemtaxRate);
                        }
                        else if (oldItemTaxRateHistory != null && newItemTaxRateHistory != null)
                        {
                            string oldVendor = db.VendorMaster.FirstOrDefault(p => p.Id == oldItemTaxRateHistory.VendorId)?.VendorName;
                            string newVendor = db.VendorMaster.FirstOrDefault(p => p.Id == newItemTaxRateHistory.VendorId)?.VendorName;
                            string oldTaxName = db.TaxMaster.FirstOrDefault(p => p.TaxId == oldItemTaxRateHistory.TaxId)?.TaxName;
                            string newTaxName = db.TaxMaster.FirstOrDefault(p => p.TaxId == newItemTaxRateHistory.TaxId)?.TaxName;
                            if (oldVendor != newVendor || oldTaxName != newTaxName || oldItemTaxRateHistory.TaxRatePercentage != newItemTaxRateHistory.TaxRatePercentage)
                            {
                                historyDetailItemtaxRate = new HistoryDetailViewModel();
                                historyDetailItemtaxRate.ColumnName = "Vendor Tax & additional rates <img src='/images/modified.png' class='img-fluid' style='height: 21px;'>";
                                historyDetailItemtaxRate.OldValue = "Vendor: " + oldVendor + " | " + "Tax: " + oldTaxName + " | " + "Tax Percentage: " + oldItemTaxRateHistory.TaxRatePercentage;
                                historyDetailItemtaxRate.NewValue = "Vendor: " + newVendor + " | " + "Tax: " + newTaxName + " | " + "Tax Percentage: " + newItemTaxRateHistory.TaxRatePercentage;
                                historyDetailListViewModel.HistoryDetails.Add(historyDetailItemtaxRate);
                            }
                        }
                    }
                }

                response.Data = historyDetailListViewModel;
                response.Message = $"{CommonString.Success}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo ViewHistoryDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"View History Detail {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel GetItemCategoryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfItemCat = (from ic in db.ItemCode
                                                      join cat in db.ItemCategory on ic.ItemCategoryId equals cat.ItemCategoryId
                                                      where cat.Status == (int)StatusEnum.Active
                                                      where ic.Status == (int)StatusEnum.Active
                                                      orderby cat.ItemCategoryName ascending
                                                      select new SelectListItem()
                                                      {
                                                          Text = cat.ItemCategoryName,
                                                          Value = cat.ItemCategoryId.ToString(),
                                                      }).Distinct().ToList();
                if (listOfItemCat == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfItemCat;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemCategoryFilterData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItemCategoryFilterData failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetItemClassFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfItemClass = (from ic in db.ItemCode
                                                        join cls in db.ItemClass on ic.ItemClassId equals cls.ItemClassId
                                                        where cls.Status == (int)StatusEnum.Active
                                                        where ic.Status == (int)StatusEnum.Active
                                                        orderby cls.ItemClassName ascending
                                                        select new SelectListItem()
                                                        {
                                                            Text = cls.ItemClassName,
                                                            Value = cls.ItemClassId.ToString(),
                                                        }).Distinct().ToList();
                if (listOfItemClass == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfItemClass;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemCategoryFilterData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItemCategoryFilterData failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetItemDescriptionFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfItemDescription = (from ic in db.ItemCode
                                                              where ic.Status == (int)StatusEnum.Active
                                                              orderby ic.ItemDescription ascending
                                                              select new SelectListItem()
                                                              {
                                                                  Text = ic.ItemDescription,
                                                                  Value = ic.ItemCodeId.ToString(),
                                                              }).Distinct().ToList();
                if (listOfItemDescription == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfItemDescription;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemDescriptionFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItemDescriptionFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetItemCodeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfItemCode = (from ic in db.ItemCode
                                                       where ic.Status == (int)StatusEnum.Active
                                                       orderby ic.ItemCodeName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = ic.ItemCodeName,
                                                           Value = ic.ItemCodeId.ToString(),
                                                       }).Distinct().ToList();
                if (listOfItemCode == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfItemCode;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemCodeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItemCodeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetGLCodeIncomeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfGLCodeIncome = (from ic in db.ItemCode
                                                           join a in db.EquipmentGLCode on ic.GLCodeIdIncome equals a.EquipmentGLCodeId into aa
                                                           from gl in aa.DefaultIfEmpty()
                                                           where ic.Status == (int)StatusEnum.Active
                                                           orderby gl.GLCode ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = gl.GLCode + " - " + gl.GLName,
                                                               Value = gl.EquipmentGLCodeId.ToString(),
                                                           }).Distinct().ToList().Where(p => p.Text != null).ToList();
                if (listOfGLCodeIncome == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfGLCodeIncome;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetGLCodeIncomeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetGLCodeIncomeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetGLCodeExpenseFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfGLCodeExpense = (from ic in db.ItemCode
                                                            join a in db.EquipmentGLCode on ic.GLCodeIdExpense equals a.EquipmentGLCodeId into aa
                                                            from gl in aa.DefaultIfEmpty()
                                                            where ic.Status == (int)StatusEnum.Active
                                                            orderby gl.GLCode ascending
                                                            select new SelectListItem()
                                                            {
                                                                Text = gl.GLCode + " - " + gl.GLName,
                                                                Value = gl.EquipmentGLCodeId.ToString(),
                                                            }).Distinct().ToList().Where(p => p.Text != null).ToList();
                if (listOfGLCodeExpense == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfGLCodeExpense;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetGLCodeExpenseFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetGLCodeExpenseFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel AddEditMoreItem(Guid itemId, Guid detailTableId, string itemName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AddMoreItemViewModal moreitemViewModel = new AddMoreItemViewModal();
                if (detailTableId != Guid.Empty)  //Edit Mode
                {

                    moreitemViewModel = new AddMoreItemViewModal();
                    moreitemViewModel = (from a in db.ItemCode
                                         where a.Status != (int)StatusEnum.Deleted
                                         && a.ItemCodeId == detailTableId
                                         select new AddMoreItemViewModal()
                                         {
                                             MId = a.ItemCodeId,
                                             MItemCodeName = a.ItemCodeName,
                                             MItemDescription = a.ItemDescription,
                                             MItemCategoryId = a.ItemCategoryId.Value,
                                             MItemClassId = a.ItemClassId,
                                             MStockedItems = a.StockedItems,
                                             MIsCustomerRate = a.IsCustomerRate,
                                             MIsTaxable = a.IsTaxable,
                                             MGLCodeIdIncome = a.GLCodeIdIncome,
                                             MGLCodeIdExpense = a.GLCodeIdExpense.Value,
                                             MApprovedStatus = a.ApprovedStatus,
                                             CreatedBy = (Guid)a.CreatedBy,
                                             CreatedDate = a.CreatedDate,
                                             UpdatedBy = a.UpdatedBy,
                                             UpdatedDate = a.UpdatedDate,
                                             Status = a.Status,
                                             MSerialNumber = a.SerialNumber,
                                             MItemDescriptionTitle = a.ItemDescription,
                                         }).FirstOrDefault();
                }
                //Add Mode
                else
                {
                    moreitemViewModel.MItemCodeName = itemName;
                }

                #region Common Code for AddEdit Mode

                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };

                moreitemViewModel.MListOfStatus = (from s in db.Status
                                                   where s.Description != "Deleted"
                                                   orderby s.Description ascending
                                                   select new SelectListItem()
                                                   {
                                                       Text = s.Description,
                                                       Value = s.StatusID.ToString(),
                                                   }).ToList();
                moreitemViewModel.MListOfItemClass = (from ic in db.ItemClass
                                                      where ic.Status == (int)StatusEnum.Active
                                                      orderby ic.ItemClassName ascending
                                                      select new SelectListItem
                                                      {
                                                          Text = ic.ItemClassName,
                                                          Value = ic.ItemClassId.ToString()
                                                      }).ToList();
                moreitemViewModel.MListOfCategories = (from g in db.ItemCategory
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

                moreitemViewModel.MListOfGLCodeIncome = (from title in db.EquipmentGLCode
                                                         join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                                         from atm in aa.DefaultIfEmpty()
                                                         where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Income
                                                         && title.Status == (int)StatusEnum.Active
                                                         orderby title.GLCode ascending
                                                         select new GlCodeSelectListItem()
                                                         {
                                                             GLCode = title.GLCode + " - " + title.GLName,
                                                             Id = title.EquipmentGLCodeId,
                                                             ParentId = title.ParentGLCodeId,
                                                             AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                                         }).ToList();
                moreitemViewModel.MListOfGLCodeExpense = (from title in db.EquipmentGLCode
                                                          join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                                          from atm in aa.DefaultIfEmpty()
                                                          where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Expense
                                                          && title.Status == (int)StatusEnum.Active
                                                          orderby title.GLCode ascending
                                                          select new GlCodeSelectListItem()
                                                          {
                                                              GLCode = title.GLCode + " - " + title.GLName,
                                                              Id = title.EquipmentGLCodeId,
                                                              ParentId = title.ParentGLCodeId,
                                                              AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                                          }).ToList();
                moreitemViewModel.MListOfEmployeeTitle = (from title in db.EmployeeTitle
                                                          where title.Status == (int)StatusEnum.Active
                                                          orderby title.EmployeeTitleName ascending
                                                          select new SelectListItem()
                                                          {
                                                              Text = title.EmployeeTitleName,
                                                              Value = title.EmployeeTitleName.ToString(),
                                                          }).ToList();
                moreitemViewModel.MListOfStockedItems = yesNoList;
                moreitemViewModel.MListOfSerialNumber = yesNoList;

                #endregion

                response.Data = moreitemViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo AddEditMoreItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                if (detailTableId != Guid.Empty)  //Edit Mode
                    response.Message = $"Edit ItemCode failed.";
                else
                    response.Message = $"Add ItemCode failed.";
            }
            return response;
        }

        public CustomerPriceSheetDetailViewModel AddCustomerItemPriceCostInfo(long? vendorId)
        {
            try
            {
                List<SelectListItem> approvedStatusList = new List<SelectListItem>
                {
                    new SelectListItem{ Text=ApprovedStatusEnum.Approved.ToString(), Value = ((int)ApprovedStatusEnum.Approved).ToString() },
                    new SelectListItem{ Text=ApprovedStatusEnum.Pending.ToString() , Value = ((int)ApprovedStatusEnum.Pending).ToString() },
                };
                CustomerPriceSheetDetailViewModel customerPriceSheetDetailViewModel = new CustomerPriceSheetDetailViewModel
                {
                    ListOfTaxable = CommonMethods.YesNoDropDownList(),
                    ListOfApprovedStatus = approvedStatusList,
                    ListOfCustomer = (from c in db.Customer
                                      where c.Status == (int)StatusEnum.Active
                                      select new SelectListItem()
                                      {
                                          Text = c.CustomerName,
                                          Value = c.CustomerId.ToString()
                                      }).ToList()
                };


                if (vendorId.HasValue)
                {
                    customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                                                       where uomcv.Status == (int)StatusEnum.Active
                                                                                           && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                           && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                                           && (uomcv.CustomerId == vendorId.Value || uomcv.CustomerId == null)
                                                                                       orderby uomcv.CreatedDate
                                                                                       select new SelectListItem()
                                                                                       {
                                                                                           Text = uomcv.UnitOfMeasureName,
                                                                                           Value = uomcv.Id.ToString(),
                                                                                       }).ToList();

                }


                return customerPriceSheetDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo AddCustomerItemPriceCostInfo - {ex}");
                return null;
            }
        }


        public ApiResponseModel GetPriceCostInfo(ItemPriceCostInfoSearchRequestViewModel model)
        {
            try
            {
                SearchRequestModel searchRequest = model.SearchRequest;
                ApiResponseModel response = new ApiResponseModel();

                // Get change records for AddOrUpdate and Delete
                List<ItemPriceCostInfoViewModel> changeRecord = model.PriceCostInfoList
                    .Where(s => s.Status == "AddOrUpdate").ToList();

                List<ItemPriceCostInfoViewModel> newrecord = changeRecord.Where(s => s.PriceCostInfoId == 0).ToList();

                var updatedrecords = changeRecord
                    .Where(s => s.PriceCostInfoId != 0)
                    .Select(s => s.PriceCostInfoId).ToList();

                var deletechangeRecord = model.PriceCostInfoList
                    .Where(s => s.Status == "Delete" && s.PriceCostInfoId != 0)
                    .Select(s => s.PriceCostInfoId).ToList();

                ItemPriceCostInfoViewModelData priceCostInfoData = new ItemPriceCostInfoViewModelData();
                var priceCostInfos = (from pci in db.ItemPriceCostInfo
                                      join vm in db.VendorMaster on pci.VendorId equals vm.Id into cc
                                      from venmstr in cc.DefaultIfEmpty()
                                      join a in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals a.Id into aa
                                      from uomcv in aa.DefaultIfEmpty()
                                      where pci.ItemCodeId == model.ItemCodeId
                                            && !updatedrecords.Contains(pci.PriceCostInfoId)  // Exclude updated records
                                            && !deletechangeRecord.Contains(pci.PriceCostInfoId)  // Exclude deleted records
                                      orderby venmstr.VendorName, uomcv.UnitOfMeasureName
                                      select new ItemPriceCostInfoViewModel
                                      {
                                          UniqueId = Guid.NewGuid(),
                                          PriceCostInfoId = pci.PriceCostInfoId,
                                          ItemCodeId = pci.ItemCodeId,
                                          VendorId = pci.VendorId,
                                          VendorName = venmstr.VendorName,
                                          Price = pci.Price,
                                          UOMforCustomerAndVendorId = pci.UOMforCustomerAndVendorId,
                                          UnitOfMeasureName = uomcv.UnitOfMeasureName,
                                          ApprovedStatus = pci.ApprovedStatus,
                                          ApprovedBy = pci.ApprovedBy,
                                          RejectReason = pci.RejectReason,
                                          AddEditAction = pci.AddEditAction,
                                      }).ToList();

                if (newrecord.Count() > 0)
                {
                    priceCostInfos.AddRange(newrecord);
                }
                var data = priceCostInfos.AsQueryable();
                // priceCostInfos = priceCostInfos.ApplyFiltering(SearchRequest.request.Filters);
                priceCostInfoData.Total = priceCostInfos.Count();
                //priceCostInfos = priceCostInfos.ApplySorting(SearchRequest.request.Sorts);
                data = data.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                priceCostInfoData.Data = data.ToList();
                response.Data = priceCostInfoData;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetPriceCostInfo - {ex}");

                return null;
            }
        }

        public ApiResponseModel GetCustomerPriceSheet(CustomerPriceSheetDetailSearchRequest model)
        {
            try
            {
                SearchRequestModel searchRequest = model.SearchRequest;
                ApiResponseModel response = new ApiResponseModel();

                // Get change records for AddOrUpdate and Delete
                List<CustomerPriceSheetDetailViewModel> changeRecord = model.CustomerPriceSheet
                    .Where(s => s.Status == "AddOrUpdate").ToList();

                List<CustomerPriceSheetDetailViewModel> newrecord = changeRecord.Where(s => s.Id == Guid.Empty).ToList();

                var updatedrecords = changeRecord
                    .Where(s => s.Id != Guid.Empty)
                    .Select(s => s.Id).ToList();

                var deletechangeRecord = model.CustomerPriceSheet
                    .Where(s => s.Status == "Delete" && s.Id != Guid.Empty)
                    .Select(s => s.Id).ToList();
                CustomerPriceSheetDetailViewModelData customerPriceSheetData = new CustomerPriceSheetDetailViewModelData();
                var customerPriceSheet = (from cpd in db.CustomerPriceSheetDetail
                                          join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                          join cu in db.Customer on cp.CustomerId equals cu.CustomerId into cus
                                          from cumstr in cus.DefaultIfEmpty()
                                          join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                          where cpd.IsDeleted == false
                                          && cpd.ItemCodeId == model.ItemCodeId
                                          select new CustomerPriceSheetDetailViewModel()
                                          {
                                              UniqueId = Guid.NewGuid(),
                                              Id = cpd.Id,
                                              CustomerPriceSheetId = cpd.CustomerPriceSheetId,
                                              ItemCodeId = cpd.ItemCodeId,
                                              CustomerId = cp.CustomerId,
                                              CustomerName = cumstr.CustomerName,
                                              UOMForCustomerAndVendorId = cpd.UOMForCustomerAndVendorId,
                                              UnitOfMeasureName = uomcv.UnitOfMeasureName,
                                              Price = cpd.Price,
                                              Taxable = cpd.Taxable,
                                              ApprovedStatus = cpd.ApprovedStatus,
                                              ApprovedBy = cpd.ApprovedBy,
                                              RejectReason = cpd.RejectReason ?? "",
                                              IsDeleted = cpd.IsDeleted,
                                              AddEditAction = cpd.AddEditAction,
                                          }).ToList();


                if (newrecord.Count() > 0)
                {
                    customerPriceSheet.AddRange(newrecord);
                }
                var data = customerPriceSheet.AsQueryable();
                customerPriceSheetData.Total = customerPriceSheet.Count();
                data = data.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                customerPriceSheetData.Data = data.ToList();

                response.Data = customerPriceSheetData;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetCustomerPriceSheet - {ex}");

                return null;
            }
        }

        public ApiResponseModel ItemPriceConstDuplicateCheck(Guid ItemCodeId, long VendorId, Guid UOMforCustomerAndVendorId, long PriceCostInfoId)
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            try
            {
                bool IsDuplicate = true;
                IsDuplicate = db.ItemPriceCostInfo.Any(s => s.VendorId == VendorId &&
                                    s.UOMforCustomerAndVendorId == UOMforCustomerAndVendorId &&
                                    s.ItemCodeId == ItemCodeId &&
                                    s.PriceCostInfoId != PriceCostInfoId);
                apiResponse.Data = IsDuplicate;


            }
            catch (Exception)
            {

            }
            return apiResponse;
        }
        public ApiResponseModel CustomerPriceCostDuplicateCheck(Guid id, Guid uOMForCustomerAndVendorId, Guid itemCodeId, long customerId)
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            try
            {
                bool IsDuplicate = true;
                IsDuplicate = (from cpd in db.CustomerPriceSheetDetail
                               join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                               where cpd.UOMForCustomerAndVendorId == uOMForCustomerAndVendorId
                               && cpd.ItemCodeId == itemCodeId
                               && cpd.Id != id
                               && cp.CustomerId == customerId
                               select cpd
                                  ).Any();
                apiResponse.Data = IsDuplicate;

            }
            catch (Exception)
            {

            }
            return apiResponse;
        }

        public ApiResponseModel ImportExcelSave(List<ItemCodeListViewModel> request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var dataSet = new DataSet();

                DataTable ICModelListdt = _CommonRepo.ToDataTable(request.Select(p => new
                {
                    p.ItemCategoryName,
                    p.ItemClassName,
                    p.ItemCodeName,
                    p.ItemDescription,
                    p.GLCodeInc,
                    p.GLNameInc,
                    p.GLCodeExp,
                    p.GLNameExp,
                    p.SerialNumber,
                    p.StockedItem,
                    p.CustomerRate,
                    p.IsTaxable
                }).ToList());

                // Increase the command timeout (e.g., 2 minutes = 120 seconds)
                short commandTimeout = 120; // Timeout in seconds

                List<ItemCodeListViewModel> model = new List<ItemCodeListViewModel>();
                db.LoadStoredProc("dbo.SP_ImportItemcode", true, commandTimeout)
                    .WithSqlParam("@CreatedBy", adminUserId)
                    .WithSqlParam("@ItemCodeListData", ICModelListdt)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<ItemCodeListViewModel>().ToList();
                   });
                if (model.Count() > 0)
                {
                    var ids = model.Where(s => string.IsNullOrEmpty(s.RejectReason)).Select(s => s.ItemCodeId).ToList();
                    var list = db.ItemCode.Where(s => ids.Contains(s.ItemCodeId)).ToList();

                    bool IsSyncWithQuickbook = false;
                    string SyncItemCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCode")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCode) ?
                                            bool.Parse(SyncItemCode) : false;

                    if (IsSyncWithQuickbook)
                    {
                        foreach (var itemcode in list)
                        {
                            List<ItemCode> mitemCodeList = new List<ItemCode>();
                            mitemCodeList = db.ItemCode.Where(r => r.ItemCodeId != itemcode.ItemCodeId && r.ItemCodeName.ToLower() == itemcode.ItemCodeName.ToLower()).ToList();

                            var MItemCodeDeleteIds = string.Empty;
                            if (mitemCodeList.Count() > 0)
                            {
                                MItemCodeDeleteIds = string.Join(",", mitemCodeList.Where(r => r.Status == (int)StatusEnum.Deleted).Select(r => r.ItemCodeId.ToString()));
                            }

                            _quickbookRepository.SyncItemCodeWithQuickBooks(itemcode, MItemCodeDeleteIds, mitemCodeList);
                        }
                    }
                }
                response.Data = model.Where(s => !string.IsNullOrEmpty(s.RejectReason));
                response.Message = $"ItemCode {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo ImportExcelSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ItemCodeRepo Import Excel {CommonString.SaveFailedMsg}";
            }
            return response;
        }
    }
}
