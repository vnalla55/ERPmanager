using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Microsoft.AspNetCore.Hosting;
using Rogue.API.Helpers;
using Rogue.API.CustomBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.DBModels;
using System.Net;
using Microsoft.Graph.Models;

namespace Rogue.API.Repository
{
    public interface IItemRepo
    {
        ApiResponseModel GetAllItem(SearchRequestModel searchRequest);
        ItemViewModel Add();
        bool IsDuplicateItemName(string itemName, Guid itemId);
        ApiResponseModel GetPriceCostInfo(ItemPriceCostInfoSearchRequestViewModel model);

        ApiResponseModel GetCustomerPriceSheet(CustomerPriceSheetDetailSearchRequest model);
        bool IsDuplicateItemCodeNameDescribation(Guid itemcodeId, long itemCategoryId, string itemDescription);
        ApiResponseModel SaveItem(ItemViewModel request, string userId, string changesMadeBy);
        ApiResponseModel GetItem(Guid itemId);
        ItemDetailViewModel GetItemDetailByName(long vendorId, Guid itemId);
    }
    public class ItemRepo : IItemRepo
    {
        private readonly ILogger<ItemRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly ICommonRepo _CommonRepo;

        public ItemRepo(ILogger<ItemRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, ICommonRepo commonRepo)
        {
            _logger = logger;
            db = _db;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _CommonRepo = commonRepo;
        }
        public ApiResponseModel GetAllItem(SearchRequestModel searchRequest)
        {
            try
            {
                ItemListViewModelData itemListViewModelData = new ItemListViewModelData();
                ApiResponseModel response = new ApiResponseModel();
                IQueryable<ItemListViewModel> query = from ic in db.Item
                                                      join glInc in db.EquipmentGLCode on ic.GLCodeIdIncome equals glInc.EquipmentGLCodeId into glIncGroup
                                                      from glInc in glIncGroup.DefaultIfEmpty()
                                                      join glExp in db.EquipmentGLCode on ic.GLCodeExpenseNonBillable equals glExp.EquipmentGLCodeId into glExpGroup
                                                      from glExp in glExpGroup.DefaultIfEmpty()
                                                      where ic.Status != 3
                                                      orderby ic.CreatedDate descending
                                                      select new ItemListViewModel
                                                      {
                                                          Id = ic.Id,
                                                          ItemName = ic.ItemName,
                                                          ItemDescription = ic.ItemDescription,
                                                          GLCodeIdIncome = glInc != null ? (glInc.GLCode + " - " + glInc.GLName) : null,
                                                          GLCodeExpenseNonBillable = glExp != null ? (glExp.GLCode + " - " + glExp.GLName) : null,
                                                          SerialNumber = ic.SerialNumber,
                                                          StockedItems = ic.StockedItems == 1 ? "Yes" : "No",
                                                          Status = ic.Status,
                                                          AttachToCustomerRate = ic.AttachToCustomerRate ? "Yes" : "No",
                                                          IsTaxable = ic.IsTaxable ? "Yes" : "No",
                                                          ApprovedStatus = ic.ApprovedStatus
                                                      };

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    query = query.Where(e => e.ItemName.ToLower().Contains(searchTextLower) || (!string.IsNullOrEmpty(e.GLCodeIdIncome) && e.GLCodeIdIncome.ToLower().Contains(searchTextLower))
                    || (!string.IsNullOrEmpty(e.GLCodeExpenseNonBillable) && e.GLCodeExpenseNonBillable.ToLower().Contains(searchTextLower)) || (!string.IsNullOrEmpty(e.SerialNumber) && e.SerialNumber.ToLower().Contains(searchTextLower))
                    );
                }
                query = query.ApplyFiltering(searchRequest.request.Filters);
                itemListViewModelData.Total = query.Count();
                query = query.ApplySorting(searchRequest.request.Sorts);
                query = query.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                itemListViewModelData.Data = query.ToList();
                response.Data = itemListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Item GetAllItemCode - {ex}");
                return null;
            }
        }

        public ItemViewModel Add()
        {
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ItemViewModel itemCodeViewModel = new ItemViewModel
                {
                    ListOfStatus = db.Status
                        .Where(s => s.Description != "Deleted")
                        .OrderBy(s => s.Description)
                        .Select(s => new SelectListItem
                        {
                            Text = s.Description,
                            Value = s.StatusID.ToString(),
                        }).ToList(),

                    ListOfItemClass = db.ItemClass
                        .Where(ic => ic.Status == (int)StatusEnum.Active)
                        .OrderBy(ic => ic.ItemClassName)
                        .Select(ic => new SelectListItem
                        {
                            Text = ic.ItemClassName,
                            Value = ic.ItemClassId.ToString()
                        }).ToList(),

                    ListOfCategories = db.ItemCategory
                        .Where(g => g.Status == (int)StatusEnum.Active)
                        .OrderBy(g => g.ItemCategoryName)
                        .Select(g => new CategorySelectListItem()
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
                                           && title.IsBillable == false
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
                };

                return itemCodeViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemRepo Add - {ex}");
                return null;
            }
        }
        public bool IsDuplicateItemName(string itemName, Guid itemId)
        {
            try
            {
                return db.Item.Any(p => p.Status != (int)StatusEnum.Deleted && p.Id != itemId &&
                                            (p.ItemName.Trim() == itemName.Trim()));
            }
            catch (Exception ex)
            {
                _logger.LogError($"IsDuplicateItemCodeName - {ex}");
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

        public ApiResponseModel SaveItem(ItemViewModel request, string userId, string changesMadeBy)
        {
            var response = new ApiResponseModel();
            try
            {
                using var transaction = db.Database.BeginTransaction();
                try
                {
                    var isNewItem = request.Id == Guid.Empty;
                    var item = isNewItem
                        ? new Item { Id = Guid.NewGuid(), CreatedBy = Guid.Parse(userId), CreatedDate = DateTime.UtcNow }
                        : db.Item.Find(request.Id);

                    if (item == null) return response;

                    item.ItemName = request.ItemName;
                    item.Status = request.Status;
                    item.SerialNumber = request.SerialNumber;
                    item.StockedItems = request.StockedItems == 1 ? 1 : 0;
                    item.AttachToCustomerRate = request.AttachToCustomerRate;
                    item.ItemDescription = request.ItemDescription;
                    item.IsTaxable = request.IsTaxable;
                    item.GLCodeIdIncome = request.GLCodeIdIncome;
                    item.GLCodeExpenseNonBillable = request.GLCodeExpenseNonBillable;
                    item.ApprovedStatus = request.ApprovedStatus == 0 ? (int)ApprovedStatusEnum.Pending : request.ApprovedStatus;
                    item.UpdatedBy = Guid.Parse(userId);
                    item.UpdatedDate = DateTime.UtcNow;

                    if (isNewItem)
                    {
                        db.Item.Add(item);
                        db.SaveChanges();
                        var newItemCodeMapping = new ItemCodeMapping
                        {
                            Id = Guid.NewGuid(),
                            ItemId = item.Id,
                            ItemCodeId = Guid.NewGuid()
                        };

                        db.ItemCodeMapping.Add(newItemCodeMapping);
                        db.SaveChanges();
                    }

                    transaction.Commit();

                    response.Message = "Item saved successfully";
                    response.Data = item.Id;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"SaveItem - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = "Failed to save Item";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"SaveItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Failed to save Item";
            }
            return response;
        }
        public ApiResponseModel GetItem(Guid itemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem { Text = "Yes", Value = "Yes" },
                    new SelectListItem { Text = "No", Value = "No" },
                };

                var item = (from ic in db.Item
                            where ic.Status != (int)StatusEnum.Deleted && ic.Id == itemId
                            select new ItemViewModel
                            {
                                Id = ic.Id,
                                ItemName = ic.ItemName,
                                ItemDescription = ic.ItemDescription,
                                SerialNumber = ic.SerialNumber,
                                StockedItems = ic.StockedItems,
                                AttachToCustomerRate = ic.AttachToCustomerRate,
                                IsTaxable = ic.IsTaxable,
                                GLCodeIdIncome = ic.GLCodeIdIncome,
                                GLCodeExpenseNonBillable = ic.GLCodeExpenseNonBillable,
                                ApprovedStatus = ic.ApprovedStatus,
                                CreatedBy = ic.CreatedBy,
                                CreatedDate = ic.CreatedDate,
                                UpdatedBy = ic.UpdatedBy,
                                UpdatedDate = ic.UpdatedDate,
                                Status = ic.Status
                            }).FirstOrDefault();

                if (item != null)
                {
                    item.ListOfGLCodeIncome = GetHierarchicalGLCodes((int)IncomeExpenseEnum.Income, item.GLCodeIdIncome);
                    item.ListOfGLCodeExpense = GetHierarchicalGLCodes((int)IncomeExpenseEnum.Expense, item.GLCodeExpenseNonBillable);
                    item.ListOfStatus = db.Status
                        .Where(s => s.Description != "Deleted")
                        .OrderBy(s => s.Description)
                        .Select(s => new SelectListItem { Text = s.Description, Value = s.StatusID.ToString() })
                        .ToList();
                    item.ListOfEmployeeTitle = (from title in db.EmployeeTitle
                                                where title.Status == (int)StatusEnum.Active
                                                orderby title.EmployeeTitleName ascending
                                                select new SelectListItem()
                                                {
                                                    Text = title.EmployeeTitleName,
                                                    Value = title.EmployeeTitleName.ToString(),
                                                }).ToList();
                    item.ListOfStockedItems = yesNoList;
                    item.ListOfSerialNumber = yesNoList;
                    item.ItemTaxRatesDetailViewModels = (from itr in db.ItemTaxRatesDetail
                                                         join vm in db.VendorMaster on itr.VendorId equals vm.Id into cc
                                                         from venmstr in cc.DefaultIfEmpty()
                                                         join a in db.TaxMaster on itr.TaxId equals a.TaxId into aa
                                                         from tax in aa.DefaultIfEmpty()
                                                         where itr.ItemId == item.Id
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

                    response.Data = item;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "Item not found.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "An error occurred while retrieving the item.";
            }
            return response;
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
                                      where pci.ItemId == model.ItemCodeId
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
                                          && cpd.ItemId == model.ItemCodeId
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
                _logger.LogError($"ItemRepo GetCustomerPriceSheet - {ex}");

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
                                    s.ItemId == ItemCodeId &&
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
                               && cpd.ItemId == itemCodeId
                               && cpd.Id != id
                               && cp.CustomerId == customerId  && cpd.IsDeleted == false
                               select cpd
                                  ).Any();
                apiResponse.Data = IsDuplicate;

            }
            catch (Exception)
            {

            }
            return apiResponse;
        }

        private List<GlCodeSelectListItem> GetHierarchicalGLCodes(int type, Guid? selectedId)
        {
            var glCodes = (from title in db.EquipmentGLCode
                           join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                           from atm in aa.DefaultIfEmpty()
                           where atm.IncomeTypeOrExpenseType == type
                           && title.Status == (int)StatusEnum.Active
                           && (type != (int)IncomeExpenseEnum.Expense || title.IsBillable == false)
                           orderby title.GLCode ascending
                           select new GlCodeSelectListItem
                           {
                               GLCode = title.GLCode + " - " + title.GLName,
                               Id = title.EquipmentGLCodeId,
                               ParentId = title.ParentGLCodeId,
                               AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                           }).ToList();

            return BuildHierarchy(glCodes, selectedId);
        }

        private List<GlCodeSelectListItem> BuildHierarchy(List<GlCodeSelectListItem> allGLCodes, Guid? selectedId, Guid? parentId = null, int level = 0)
        {
            var hierarchicalList = new List<GlCodeSelectListItem>();

            foreach (var glCode in allGLCodes.Where(x => x.ParentId == parentId))
            {
                // Apply indentation for hierarchy
                string indent = new string('\u00A0', level * 4);
                glCode.GLCode = indent + glCode.GLCode;

                hierarchicalList.Add(glCode);

                // Recursively add child GL codes
                hierarchicalList.AddRange(BuildHierarchy(allGLCodes, selectedId, glCode.Id, level + 1));
            }
            return hierarchicalList;
        }

        #region GetItemDetailByName
        /// <summary>
        /// Retrieves detailed information about an item based on the specified item ID and vendor ID.
        /// This function is identical to GetItemDetail but replaces ItemCodeName with ItemName.
        /// </summary>
        /// <param name="vendorId">The unique identifier for the vendor.</param>
        /// <param name="itemId">The unique identifier for the item.</param>
        /// <returns>
        /// An <see cref="ItemDetailViewModel"/> containing the item details.
        /// </returns>
        public ItemDetailViewModel GetItemDetailByName(long vendorId, Guid itemId)
        {
            try
            {
                ItemDetailViewModel itemDetailViewModel = (from map in db.ItemCodeMapping
                                                           join it in db.Item on map.ItemId equals it.Id
                                                           join ic in db.ItemCode on map.ItemCodeId equals ic.ItemCodeId
                                                           join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                           join GLIncome in db.EquipmentGLCode on ic.GLCodeIdIncome equals GLIncome.EquipmentGLCodeId into GLCodeIncomeJoin
                                                           from GLIncome in GLCodeIncomeJoin.DefaultIfEmpty()
                                                           join GLCodeExpense in db.EquipmentGLCode on ic.GLCodeIdExpense equals GLCodeExpense.EquipmentGLCodeId into GLCodeExpenseJoin
                                                           from GLCodeExpense in GLCodeExpenseJoin.DefaultIfEmpty()
                                                           where ic.Status != (int)StatusEnum.Deleted
                                                           && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           && map.ItemId == itemId
                                                           select new ItemDetailViewModel()
                                                           {
                                                               ItemName = it.ItemName,
                                                               ItemDescription = it.ItemDescription,
                                                               GLCodeIncome = $"{GLIncome.GLCode} - {GLIncome.GLName}",
                                                               GLCodeExpense = $"{GLCodeExpense.GLCode} - {GLCodeExpense.GLName}"
                                                           }).FirstOrDefault();

                if (itemDetailViewModel != null)
                {
                    itemDetailViewModel.DisplyItemTaxDetails = (from itd in db.ItemTaxRatesDetail
                                                                join itm in db.ItemCode on itd.ItemCodeId equals itm.ItemCodeId
                                                                join tm in db.TaxMaster on itd.TaxId equals tm.TaxId
                                                                where itd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                && itm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                && itm.Status == (int)StatusEnum.Active
                                                                && itd.VendorId == vendorId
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
                                                                  where pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                  && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                  && ic.Status == (int)StatusEnum.Active
                                                                  && pci.VendorId == vendorId
                                                                  orderby uomcv.UnitOfMeasureName
                                                                  select new DisplyItemPriceDetail
                                                                  {
                                                                      UnitOfMeasureId = pci.UOMforCustomerAndVendorId,
                                                                      Price = pci.Price,
                                                                      UnitOfMeasureName = uomcv.UnitOfMeasureName
                                                                  }).ToList();

                    itemDetailViewModel.IsTaxApply = itemDetailViewModel.DisplyItemTaxDetails.Any();
                }

                return itemDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodeRepo GetItemDetailByName - {ex}");
                return null;
            }
        }
        #endregion

    }
}
