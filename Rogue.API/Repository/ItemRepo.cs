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
        ApiResponseModel DeleteItems(List<Guid> itemIds, Guid currentUserId);
        ApiResponseModel AllDelete(List<Guid> ids);
        ApiResponseModel ItemPriceConstDuplicateCheck(Guid ItemCodeId, long VendorId, Guid UOMforCustomerAndVendorId, long PriceCostInfoId);

        ApiResponseModel CustomerPriceCostDuplicateCheck(Guid id, Guid uOMForCustomerAndVendorId, Guid itemCodeId, long customerId);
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

                    if (request.Id == Guid.Empty) db.Item.Add(item);

                    db.SaveChanges();

                    if (request.ItemCodeMappings != null && request.ItemCodeMappings.Any())
                    {
                        var existingMappings = db.ItemCodeMapping.Where(m => m.ItemId == item.Id).ToList();
                        db.ItemCodeMapping.RemoveRange(existingMappings);
                        db.SaveChanges();

                        var newMappings = request.ItemCodeMappings.Select(codeId => new ItemCodeMapping
                        {
                            Id = Guid.NewGuid(),
                            ItemId = item.Id,
                            ItemCodeId = codeId
                        }).ToList();

                        db.ItemCodeMapping.AddRange(newMappings);
                        db.SaveChanges();
                    }


                    if (request.Id != Guid.Empty)//Update
                    {
                        #region Delete PriceCostInfoDetails

                        var deletePriceCostInfoDetails = request.ItemPriceCostInfos.Where(s => s.Status == "Delete").Select(s => s.PriceCostInfoId);
                        var oldItemPriceostInfolist = db.ItemPriceCostInfo.Where(s => deletePriceCostInfoDetails.Any(a => a == s.PriceCostInfoId)).ToList();
                        db.ItemPriceCostInfo.RemoveRange(oldItemPriceostInfolist);

                        #endregion

                        #region Save & Update ItemPriceCostInfo
                        var itemPriceCostaddOrUpdate = request.ItemPriceCostInfos.Where(s => s.Status == "AddOrUpdate");
                        foreach (ItemPriceCostInfoViewModel itemPrice in itemPriceCostaddOrUpdate)
                        {
                            ItemPriceCostInfo itemPriceCostInfo = db.ItemPriceCostInfo.Where(p => p.PriceCostInfoId == itemPrice.PriceCostInfoId).FirstOrDefault();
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
                            //itemPriceCostInfo.ItemCodeId = item.Id;
                            itemPriceCostInfo.VendorId = itemPrice.VendorId;
                            //itemPriceCostInfo.UnitOfMeasureId = item.UnitOfMeasureId;
                            itemPriceCostInfo.Price = itemPrice.Price;
                            itemPriceCostInfo.ApprovedBy = itemPrice.ApprovedBy;
                            itemPriceCostInfo.RejectReason = itemPrice.RejectReason;
                            itemPriceCostInfo.UOMforCustomerAndVendorId = itemPrice.UOMforCustomerAndVendorId;
                            itemPriceCostInfo.AddEditAction = itemPrice.AddEditAction;
                            itemPriceCostInfo.ItemId = item.Id;
                        }

                        #endregion


                        #region Delete Tax Rates Details
                        IQueryable<ItemTaxRatesDetail> oldItemTaxRatesDetailList = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == request.Id);
                        List<Guid> newTaxDetailsIds = request.ItemTaxRatesDetailViewModels.Select(p => p.Id).ToList();
                        List<ItemTaxRatesDetail> deleteItemTaxRatesDetailList = oldItemTaxRatesDetailList.Where(p => !newTaxDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteItemTaxRatesDetailList != null && deleteItemTaxRatesDetailList.Count > 0)
                        {
                            db.ItemTaxRatesDetail.RemoveRange(deleteItemTaxRatesDetailList);
                        }
                        #endregion

                        #region Save & Update Item Tax Rates Detail

                        foreach (ItemTaxRatesDetailViewModel itemTax in request.ItemTaxRatesDetailViewModels)
                        {
                            ItemTaxRatesDetail itemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.Id == itemTax.Id).FirstOrDefault();
                            if (itemTaxRatesDetail != null)
                            {
                                itemTaxRatesDetail.ApprovedStatus = itemTax.ApprovedStatus;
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
                            itemTaxRatesDetail.ItemCodeId = item.Id;
                            itemTaxRatesDetail.VendorId = itemTax.VendorId;
                            itemTaxRatesDetail.TaxId = itemTax.TaxId;
                            itemTaxRatesDetail.TaxRatePercentage = itemTax.TaxRatePercentage;
                            itemTaxRatesDetail.ApprovedBy = itemTax.ApprovedBy;
                            itemTaxRatesDetail.RejectReason = itemTax.RejectReason;
                            itemTaxRatesDetail.AddEditAction = itemTax.AddEditAction;
                            itemTaxRatesDetail.ItemId = item.Id;
                        }
                        #endregion


                        #region Delete Customer Price
                        var DeletecustomerItemPriceCostInfos = request.CustomerItemPriceCostInfos.Where(s => s.Status == "Delete").Select(s => s.Id);
                        var deleteCustItemPriceCostInfoist = db.CustomerPriceSheetDetail.Where(s => DeletecustomerItemPriceCostInfos.Any(a => a == s.Id)).ToList();

                        if (deleteCustItemPriceCostInfoist != null && deleteCustItemPriceCostInfoist.Count > 0)
                        {
                            foreach (var itemPriceDelete in deleteCustItemPriceCostInfoist)
                            {
                                itemPriceDelete.IsDeleted = true;
                                db.SaveChanges();
                            }
                        }

                        #endregion

                        #region save & update Customer Price Update
                        var CustomerItemPriceCostInfoslist = request.CustomerItemPriceCostInfos.Where(s => s.Status == "AddOrUpdate").ToList();
                        foreach (CustomerPriceSheetDetailViewModel itemCPD in CustomerItemPriceCostInfoslist)
                        {
                            var custPriceSheetId = db.CustomerPriceSheet.Where(r => r.CustomerId == itemCPD.CustomerId).FirstOrDefault().CustomerPriceSheetId;

                            CustomerPriceSheetDetail itemPriceCostInfo = db.CustomerPriceSheetDetail.Where(p => p.Id == itemCPD.Id).FirstOrDefault();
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
                           //itemPriceCostInfo.ItemCodeId = item.Id;
                            //itemPriceCostInfo.ItemCategoryId = (long)itemCPD.ItemCategoryId;
                            //itemPriceCostInfo.ItemClassId = itemCPD.ItemClassId;
                            itemPriceCostInfo.Taxable = itemCPD.Taxable;
                            itemPriceCostInfo.Price = itemCPD.Price;
                            itemPriceCostInfo.UOMForCustomerAndVendorId = itemCPD.UOMForCustomerAndVendorId;
                            itemPriceCostInfo.AddEditAction = itemCPD.AddEditAction;
                            itemPriceCostInfo.ItemId = item.Id;

                            //_CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.CustomerRateApproval, itemPriceCostInfo.Id.ToString(), itemPriceCostInfo.Id != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, itemPriceCostInfo.Id == Guid.Empty ? false : true);

                        }

                        #endregion

                        db.SaveChanges();
                    }
                    else
                    {
                        List<ItemPriceCostInfo> itemPriceCostInfos = request.ItemPriceCostInfos.Select(p => new ItemPriceCostInfo
                        {
                            //ItemCodeId = item.Id,
                            VendorId = p.VendorId,
                            ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                            // UnitOfMeasureId = p.UnitOfMeasureId,
                            UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                            Price = p.Price,
                            AddEditAction = p.AddEditAction,
                            CreatedDate = request.CreatedDate,
                            ItemId = item.Id
                        }).ToList();
                        db.ItemPriceCostInfo.AddRange(itemPriceCostInfos);
                        List<ItemTaxRatesDetail> itemTaxRatesDetails = request.ItemTaxRatesDetailViewModels.Select(p => new ItemTaxRatesDetail
                        {
                            Id = Guid.NewGuid(),
                            //ItemCodeId = item.Id,
                            VendorId = p.VendorId,
                            TaxId = p.TaxId,
                            TaxRatePercentage = p.TaxRatePercentage,
                            ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                            AddEditAction = p.AddEditAction,
                            CreatedDate = request.CreatedDate,
                            ItemId = item.Id,
                        }).ToList();
                        db.ItemTaxRatesDetail.AddRange(itemTaxRatesDetails);

                        #region Customer Price Add

                        if (request.CustomerItemPriceCostInfos != null && request.CustomerItemPriceCostInfos.Count() > 0)
                        {
                            var custId = request.CustomerItemPriceCostInfos.FirstOrDefault().CustomerId;
                            var custPriceSheetId = db.CustomerPriceSheet.Where(r => r.CustomerId == custId).FirstOrDefault().CustomerPriceSheetId;

                            foreach (var p in request.CustomerItemPriceCostInfos)
                            {
                                CustomerPriceSheetDetail itemCustPriceCost = new CustomerPriceSheetDetail();

                                itemCustPriceCost.CustomerPriceSheetId = custPriceSheetId;
                                //itemCustPriceCost.ItemCodeId = item.Id;
                                //itemCustPriceCost.ItemCategoryId = (long)itemCode.ItemCategoryId;
                                //itemCustPriceCost.ItemClassId = itemCode.ItemClassId;
                                itemCustPriceCost.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                                itemCustPriceCost.UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId;
                                itemCustPriceCost.Price = p.Price;
                                itemCustPriceCost.Taxable = p.Taxable;
                                itemCustPriceCost.AddEditAction = p.AddEditAction;
                                itemCustPriceCost.ItemId = item.Id;

                                db.CustomerPriceSheetDetail.AddRange(itemCustPriceCost);
                                db.SaveChanges();

                                //_CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.CustomerRateApproval, itemCustPriceCost.Id.ToString(), itemCustPriceCost.Id != Guid.Empty ? request.CreatedBy : request.CreatedBy, changesMadeBy, itemCustPriceCost.Id == Guid.Empty ? false : true);
                            }
                        }
                        #endregion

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
