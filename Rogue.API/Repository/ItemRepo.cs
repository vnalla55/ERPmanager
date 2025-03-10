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


namespace Rogue.API.Repository
{
    public interface IItemRepo
    {
        ApiResponseModel GetAllItem(SearchRequestModel searchRequest);
        ItemViewModel Add();
        bool IsDuplicateItemName(string itemName, Guid itemId);
        bool IsDuplicateItemCodeNameDescribation(Guid itemcodeId, long itemCategoryId, string itemDescription);
        ApiResponseModel SaveItem(ItemViewModel request, string userId, string changesMadeBy);
        ApiResponseModel GetItem(Guid itemId);
        ItemDetailViewModel GetItemDetailByName(long vendorId, Guid itemId);
        ApiResponseModel DeleteItems(List<Guid> itemIds, Guid currentUserId);
        ApiResponseModel AllDelete(List<Guid> ids);
    }
    public class ItemRepo : IItemRepo
    {
        private readonly ILogger<ItemRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;

        public ItemRepo(ILogger<ItemRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper)
        {
            _logger = logger;
            db = _db;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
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

                    db.SaveChanges();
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
                // Fetch Item Details directly from the Item table
                ItemDetailViewModel itemDetailViewModel = (from it in db.Item
                                                           join pci in db.ItemPriceCostInfo on it.Id equals pci.ItemId
                                                           join GLIncome in db.EquipmentGLCode on it.GLCodeIdIncome equals GLIncome.EquipmentGLCodeId into GLCodeIncomeJoin
                                                           from GLIncome in GLCodeIncomeJoin.DefaultIfEmpty()
                                                           join GLCodeExpense in db.EquipmentGLCode on it.GLCodeExpenseNonBillable equals GLCodeExpense.EquipmentGLCodeId into GLCodeExpenseJoin
                                                           from GLCodeExpense in GLCodeExpenseJoin.DefaultIfEmpty()
                                                           where it.Status != (int)StatusEnum.Deleted
                                                           && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           && it.Id == itemId
                                                           select new ItemDetailViewModel()
                                                           {
                                                               ItemName = it.ItemName,
                                                               ItemDescription = it.ItemDescription,
                                                               GLCodeIncome = GLIncome != null ? $"{GLIncome.GLCode} - {GLIncome.GLName}" : null,
                                                               GLCodeExpense = GLCodeExpense != null ? $"{GLCodeExpense.GLCode} - {GLCodeExpense.GLName}" : null
                                                           }).FirstOrDefault();

                if (itemDetailViewModel != null)
                {
                    // Fetch Tax Details directly based on ItemId
                    itemDetailViewModel.DisplyItemTaxDetails = (from itd in db.ItemTaxRatesDetail
                                                                join tm in db.TaxMaster on itd.TaxId equals tm.TaxId
                                                                where itd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                && itd.ItemId == itemId
                                                                && itd.VendorId == vendorId
                                                                orderby tm.TaxName
                                                                select new DisplyItemTaxDetail
                                                                {
                                                                    TaxId = tm.TaxId,
                                                                    TaxName = tm.TaxName,
                                                                    TaxPercentage = itd.TaxRatePercentage
                                                                }).ToList();

                    // Fetch Price Details directly using ItemId
                    itemDetailViewModel.DisplyItemPriceDetails = (from pci in db.ItemPriceCostInfo
                                                                  join uom in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals uom.Id into uomJoin
                                                                  from uomcv in uomJoin.DefaultIfEmpty()
                                                                  where pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                  && pci.ItemId == itemId
                                                                  && pci.VendorId == vendorId
                                                                  orderby uomcv.UnitOfMeasureName
                                                                  select new DisplyItemPriceDetail
                                                                  {
                                                                      UnitOfMeasureId = pci.UOMforCustomerAndVendorId,
                                                                      Price = pci.Price,
                                                                      UnitOfMeasureName = uomcv.UnitOfMeasureName
                                                                  }).ToList();

                    // Determine if Tax is applicable
                    itemDetailViewModel.IsTaxApply = itemDetailViewModel.DisplyItemTaxDetails.Any();
                }

                return itemDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemRepo GetItemDetailByName - {ex}");
                return null;
            }
        }
        #endregion
        public ApiResponseModel DeleteItems(List<Guid> itemIds, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var itemsToDelete = db.Item.Where(i => itemIds.Contains(i.Id)).ToList();

                // Checking if any items were found
                if (itemsToDelete == null || itemsToDelete.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "No items found to delete.";
                    return response;
                }

                // Updating the status of all items to 'Deleted'
                foreach (var item in itemsToDelete)
                {
                    item.Status = (int)StatusEnum.Deleted;
                }

                db.Item.UpdateRange(itemsToDelete);
                db.SaveChanges();

                response.Message = $"Items deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemRepo DeleteItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Item {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel AllDelete(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var itemsToDelete = db.Item.Where(i => ids.Contains(i.Id)).ToList();
                if (itemsToDelete.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "No items found to delete.";
                    return response;
                }

                foreach (var item in itemsToDelete)
                {
                    item.Status = (int)StatusEnum.Deleted;
                }
                db.SaveChanges();

                response.Code = (int)HttpStatusCode.OK;
                response.Message = "Item(s) deleted Successfuly.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemRepo AllDelete - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Item  {CommonString.DeleteFailedMsg}";
            }

            if (string.IsNullOrEmpty(response.Message))
            {
                response.Message = $"Item  {CommonString.DeleteMsg}";
            }

            return response;
        }
    }
}
