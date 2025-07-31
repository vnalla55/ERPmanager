using Hangfire;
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
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace Rogue.API.Repository
{
    public interface IUOMforCustomerAndVendorRepo
    {
        /// <summary>
        /// Get all UOM for customer and vendor from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllUOMforCustomerAndVendor(SearchRequestModel searchRequest);

        /// <summary>
        /// Get UOM for customer and vendor by perticular UOM for customer and vendor id from database.
        /// </summary>
        /// <param name="id">The UOMforCustomerAndVendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUOMforCustomerAndVendor(Guid id);

        /// <summary>
        /// Insert or update UOM for customer and vendor in database.
        /// </summary>
        /// <param name="request"> <see cref="UOMforCustomerAndVendorViewModel"/>The UOMforCustomerAndVendor model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveUOMforCustomerAndVendor(UOMforCustomerAndVendorViewModel request);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="UOMforCustomerAndVendorViewModel"/> object.
        /// </returns>
        UOMforCustomerAndVendorViewModel Add();

        /// <summary>
        /// Delete UOM for customer and vendor by perticular UOM for customer and vendor id from database.
        /// </summary>
        /// <param name="id">The UOMforCustomerAndVendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteUOMforCustomerAndVendor(Guid id);

        /// <summary>
        /// Change UOM for customer and vendor status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and UOMforCustomerAndVendor identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Get customer or vendor based on price list id.
        /// </summary>
        /// <param name="accountTypeId">The AccountType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillCustomerOrVendor(int priceListId);

        /// <summary>
        /// This is use for grid column UOMName dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UOMNameFilter();

        /// <summary>
        /// This is use for grid column UOM type name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UOMTypeNameFilter();

        /// <summary>
        /// This is use for grid column base UOM type name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BaseUOMTypeNameFilter();

        /// <summary>
        /// This is use for grid column base UOM Price list type name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UOMPriceListTypeNameFilter();

        /// <summary>
        /// This is use for grid column base company name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UOMCompanyNameFilter();

    }

    public class UOMforCustomerAndVendorRepo : IUOMforCustomerAndVendorRepo
    {
        private readonly ILogger<CustomerForemanRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public UOMforCustomerAndVendorRepo(ILogger<CustomerForemanRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllUOMforCustomerAndVendor(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                UOMforCustomerAndVendorListViewModelData uomForCustomerAndVendorListViewModelData = new UOMforCustomerAndVendorListViewModelData();
                List<UOMforCustomerAndVendorListViewModel> model = new List<UOMforCustomerAndVendorListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_UOMForCustomerAndVendor")
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<UOMforCustomerAndVendorListViewModel>().ToList();
                   });
                IQueryable<UOMforCustomerAndVendorListViewModel> uomForCustomerAndVendorListViewModel = model.AsQueryable<UOMforCustomerAndVendorListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.Trim().ToLower();
                    uomForCustomerAndVendorListViewModel = uomForCustomerAndVendorListViewModel.Where(e => e.UnitOfMeasureName.ToLower().Contains(searchTextLower) ||
                     e.MeasureTypeName.ToLower().Contains(searchTextLower) ||
                     e.BaseUnitName.ToLower().Contains(searchTextLower) ||
                     e.NoOfBaseUnitOfMeasure.ToString().ToLower().Contains(searchTextLower) ||
                     e.PriceListType.ToLower().Contains(searchTextLower) ||
                     e.CustomerOrVendorName.ToLower().Contains(searchTextLower) ||
                     (e.ApprovedBy != null && e.ApprovedBy.ToLower().Contains(searchTextLower)) ||
                     e.ApprovedStatusText.ToLower().Contains(searchTextLower)
                   );
                }
                uomForCustomerAndVendorListViewModel = uomForCustomerAndVendorListViewModel.ApplyFiltering(searchRequest.request.Filters);
                uomForCustomerAndVendorListViewModelData.Total = uomForCustomerAndVendorListViewModel.Count();
                uomForCustomerAndVendorListViewModel = uomForCustomerAndVendorListViewModel.ApplySorting(searchRequest.request.Sorts);
                uomForCustomerAndVendorListViewModel = uomForCustomerAndVendorListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                uomForCustomerAndVendorListViewModelData.Data = uomForCustomerAndVendorListViewModel.ToList();
                response.Data = uomForCustomerAndVendorListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo GetAllUOMforCustomerAndVendor - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetUOMforCustomerAndVendor(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UOMforCustomerAndVendorViewModel uOMforCustomerAndVendorViewModel = (from uomcv in db.UOMforCustomerAndVendor
                                                                                     join bun in db.BaseUnitOfMeasureMaster on uomcv.BaseUnitOfMeasureId equals bun.BaseUnitOfMeasureId
                                                                                     join uom in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uom.MeasureTypeId
                                                                                     where uomcv.Status != (int)StatusEnum.Deleted
                                                                                     && uomcv.Id == id
                                                                                     select new UOMforCustomerAndVendorViewModel()
                                                                                     {
                                                                                         Id = uomcv.Id,
                                                                                         UnitOfMeasureName = uomcv.UnitOfMeasureName,
                                                                                         MeasureTypeId = uomcv.MeasureTypeId,
                                                                                         //MeasureTypeName = uom.MeasureTypeName,
                                                                                         BaseUnitOfMeasureId = uomcv.BaseUnitOfMeasureId,
                                                                                         //BaseUnitOfMeasureName = bun.BaseUnitName,
                                                                                         //UnitOfMeasureId = uomcv.UnitOfMeasureId,
                                                                                         PriceListTypeId = uomcv.PriceListTypeId,
                                                                                         NoOfBaseUnitOfMeasure = uomcv.NoOfBaseUnitOfMeasure,
                                                                                         //CustomerIdOrVendorId = uomcv.PriceListTypeId == 1 ? uomcv.CustomerId : uomcv.VendorId,
                                                                                         CustomerIdOrVendorId = uomcv.CustomerId == null && uomcv.VendorId == null ? -1 : uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer ? uomcv.CustomerId : uomcv.VendorId,
                                                                                         ApprovedStatus = uomcv.ApprovedStatus,
                                                                                         ApprovedBy = uomcv.ApprovedBy,
                                                                                         RejectReason = uomcv.RejectReason,
                                                                                         CreatedBy = uomcv.CreatedBy,
                                                                                         CreatedDate = uomcv.CreatedDate,
                                                                                         UpdatedBy = uomcv.UpdatedBy,
                                                                                         UpdatedDate = uomcv.UpdatedDate,
                                                                                         Status = uomcv.Status
                                                                                     }).FirstOrDefault();
                if (uOMforCustomerAndVendorViewModel != null)
                {
                    List<SelectListItem> priceListType = new List<SelectListItem>
                    {
                            new SelectListItem{ Text="Customer", Value = "1" },
                            new SelectListItem{ Text="Vendor", Value = "2" },
                            new SelectListItem{ Text="Asset", Value = "3" },
                    };
                    SelectListItem defaultAllOption = new SelectListItem
                    {
                        Text = "All",
                        Value = "-1"
                    };
                    SelectListItem defaultAllOptionIsSelected = new SelectListItem
                    {
                        Text = "All",
                        Value = "-1",
                        Selected = true
                    };
                    uOMforCustomerAndVendorViewModel.ListOfPriceListType = priceListType;
                    uOMforCustomerAndVendorViewModel.ListOfMeasureType = (from atm in db.UnitOfMeasureTypeMaster
                                                                          where atm.Status == (int)StatusEnum.Active
                                                                          orderby atm.MeasureTypeName
                                                                          select new SelectListItem()
                                                                          {
                                                                              Text = atm.MeasureTypeName,
                                                                              Value = atm.MeasureTypeId.ToString(),
                                                                          }).ToList();
                    // OLD
                    //uOMforCustomerAndVendorViewModel.ListOfUnitOfMeasure = (from uomm in db.UnitOfMeasureMaster
                    //                                                        where uomm.Status == (int)StatusEnum.Active
                    //                                                        //&& uomm.UnitOfMeasureId == uOMforCustomerAndVendorViewModel.UnitOfMeasureId
                    //                                                        orderby uomm.UnitOfMeasureName
                    //                                                        select new SelectListItem()
                    //                                                        {
                    //                                                            Text = uomm.UnitOfMeasureName,
                    //                                                            Value = uomm.UnitOfMeasureId.ToString(),
                    //                                                        }).ToList();
                    //uOMforCustomerAndVendorViewModel.ListOfMeasureType = (from atm in db.UnitOfMeasureTypeMaster
                    //                                                      where atm.Status == (int)StatusEnum.Active 
                    //                                                     //&& atm.MeasureTypeId == uOMforCustomerAndVendorViewModel.MeasureTypeId
                    //                                                      orderby atm.MeasureTypeName
                    //                                                      select new SelectListItem()
                    //                                                      {
                    //                                                          Text = atm.MeasureTypeName,
                    //                                                          Value = atm.MeasureTypeId.ToString(),
                    //                                                      }).ToList();
                    uOMforCustomerAndVendorViewModel.ListOfBaseUnitOfMeasure = (from buom in db.BaseUnitOfMeasureMaster
                                                                                where buom.Status == (int)StatusEnum.Active
                                                                                && buom.MeasureTypeId == uOMforCustomerAndVendorViewModel.MeasureTypeId
                                                                                orderby buom.BaseUnitName
                                                                                select new SelectListItem()
                                                                                {
                                                                                    Text = buom.BaseUnitName,
                                                                                    Value = buom.BaseUnitOfMeasureId.ToString(),
                                                                                }).ToList();
                    if (uOMforCustomerAndVendorViewModel.PriceListTypeId == 1)//Customer
                    {
                        uOMforCustomerAndVendorViewModel.ListOfCustomerOrVendor = (from p in db.Customer
                                                                                   where p.Status == (int)StatusEnum.Active
                                                                                   orderby p.CustomerName
                                                                                   select new SelectListItem()
                                                                                   {
                                                                                       Text = p.CustomerName,
                                                                                       Value = p.CustomerId.ToString(),
                                                                                   }).ToList();
                        foreach (SelectListItem item in uOMforCustomerAndVendorViewModel.ListOfCustomerOrVendor)
                        {
                            if (item.Value == uOMforCustomerAndVendorViewModel.CustomerIdOrVendorId.ToString())
                                item.Selected = true;
                        }
                    }
                    else  //Vendor
                    {
                        uOMforCustomerAndVendorViewModel.ListOfCustomerOrVendor = (from p in db.VendorMaster
                                                                                   where p.Status == (int)StatusEnum.Active
                                                                                   && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                   orderby p.VendorName
                                                                                   select new SelectListItem()
                                                                                   {
                                                                                       Text = p.VendorName,
                                                                                       Value = p.Id.ToString(),
                                                                                   }).ToList();
                        foreach (SelectListItem item in uOMforCustomerAndVendorViewModel.ListOfCustomerOrVendor)
                        {
                            if (item.Value == uOMforCustomerAndVendorViewModel.CustomerIdOrVendorId.ToString())
                                item.Selected = true;
                        }
                    }
                    if (uOMforCustomerAndVendorViewModel.CustomerIdOrVendorId != -1)
                    {
                        uOMforCustomerAndVendorViewModel.ListOfCustomerOrVendor.Insert(0, defaultAllOption);
                    }
                    else
                    {
                        uOMforCustomerAndVendorViewModel.ListOfCustomerOrVendor.Insert(0, defaultAllOptionIsSelected);
                    }
                    response.Data = uOMforCustomerAndVendorViewModel;
                    response.Message = CommonString.Success;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo GetUOMforCustomerAndVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Unit of measure failed.";
            }
            return response;
        }

        public ApiResponseModel SaveUOMforCustomerAndVendor(UOMforCustomerAndVendorViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int duplicateRecordCount = 0;
                //UnitOfMeasureMaster unitOfMeasureMaster = db.UnitOfMeasureMaster.FirstOrDefault(p => p.UnitOfMeasureId == request.UnitOfMeasureId);
                if (request.PriceListTypeId == 3) // Assets
                {
                    bool Isdup = false;

                    if (request.Id != Guid.Empty)
                    {
                        Isdup = db.UOMforCustomerAndVendor.Any(x => x.UnitOfMeasureName.ToLower() == request.UnitOfMeasureName.ToLower() && x.Id != request.Id && x.PriceListTypeId == request.PriceListTypeId && x.Status != (int)StatusEnum.Deleted && x.Id != request.Id);
                    }
                    else
                    {
                        Isdup = db.UOMforCustomerAndVendor.Any(x => x.UnitOfMeasureName.ToLower() == request.UnitOfMeasureName.ToLower() && x.PriceListTypeId == request.PriceListTypeId && x.Status != (int)StatusEnum.Deleted);
                    }

                    if (!Isdup)
                    {
                        UOMforCustomerAndVendor uOMforCustomerAndVendor;
                        if (request.Id != Guid.Empty)//Update
                        {
                            uOMforCustomerAndVendor = db.UOMforCustomerAndVendor.FirstOrDefault(p => p.Id == request.Id);
                            uOMforCustomerAndVendor.UpdatedBy = request.UpdatedBy;
                            uOMforCustomerAndVendor.UpdatedDate = DateTime.UtcNow;
                            db.Entry(uOMforCustomerAndVendor).State = EntityState.Modified;
                        }
                        else //Insert
                        {
                            uOMforCustomerAndVendor = new UOMforCustomerAndVendor
                            {
                                Id = Guid.NewGuid(),
                                CreatedBy = request.CreatedBy,
                                CreatedDate = DateTime.UtcNow,
                                Status = (int)StatusEnum.Active
                            };
                            db.UOMforCustomerAndVendor.Add(uOMforCustomerAndVendor);
                        }
                        uOMforCustomerAndVendor.MeasureTypeId = request.MeasureTypeId;
                        uOMforCustomerAndVendor.BaseUnitOfMeasureId = request.BaseUnitOfMeasureId;
                        uOMforCustomerAndVendor.UnitOfMeasureName = request.UnitOfMeasureName;
                        uOMforCustomerAndVendor.NoOfBaseUnitOfMeasure = request.NoOfBaseUnitOfMeasure;
                        uOMforCustomerAndVendor.PriceListTypeId = request.PriceListTypeId;
                        uOMforCustomerAndVendor.CustomerId = null;
                        uOMforCustomerAndVendor.VendorId = null;
                        uOMforCustomerAndVendor.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        uOMforCustomerAndVendor.ApprovedBy = request.ApprovedBy;
                        uOMforCustomerAndVendor.RejectReason = request.RejectReason;
                        db.SaveChanges();
                    }
                    else
                    {
                        duplicateRecordCount++;
                    }
                }
                else
                {
                    foreach (long item in request.CustomerIdOrVendorIds)
                    {
                        bool Isdup = false;
                        long? CustVendorId = null;
                        if (item == -1)// All then set null
                            CustVendorId = null;
                        else
                            CustVendorId = 0;


                        if (request.Id != Guid.Empty)
                            //Isdup = db.UOMforCustomerAndVendor.Any(p => p.UnitOfMeasureId == request.UnitOfMeasureId && p.NoOfBaseUnitOfMeasure == request.NoOfBaseUnitOfMeasure && (request.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer ? p.CustomerId == item : p.VendorId == item) && p.Status != (int)StatusEnum.Deleted && p.Id != request.Id);
                            if (CustVendorId == null) // All   x.UnitOfMeasureId == request.UnitOfMeasureId && 
                                Isdup = db.UOMforCustomerAndVendor.Any(x => x.UnitOfMeasureName.ToLower() == request.UnitOfMeasureName.ToLower() && x.PriceListTypeId == request.PriceListTypeId && (request.PriceListTypeId == 1 ? (x.CustomerId == CustVendorId || x.CustomerId != null) : (x.VendorId == CustVendorId || x.VendorId != null)) && x.Status != (int)StatusEnum.Deleted && x.Id != request.Id);
                            else //Particular Customer Or Vendor x.UnitOfMeasureId == request.UnitOfMeasureId &&
                                Isdup = db.UOMforCustomerAndVendor.Any(x => x.UnitOfMeasureName.ToLower() == request.UnitOfMeasureName.ToLower() && x.PriceListTypeId == request.PriceListTypeId && (request.PriceListTypeId == 1 ? (x.CustomerId == item || x.CustomerId == null) : (x.VendorId == item || x.VendorId == null)) && x.Status != (int)StatusEnum.Deleted && x.Id != request.Id);
                        else
                            if (CustVendorId == null) // All  x.UnitOfMeasureId == request.UnitOfMeasureId && 
                            Isdup = db.UOMforCustomerAndVendor.Any(x => x.UnitOfMeasureName.ToLower() == request.UnitOfMeasureName.ToLower() && x.PriceListTypeId == request.PriceListTypeId && (request.PriceListTypeId == 1 ? (x.CustomerId == CustVendorId || x.CustomerId != null) : (x.VendorId == CustVendorId || x.VendorId != null)) && x.Status != (int)StatusEnum.Deleted);
                        else //Particular Customer Or Vendor x.UnitOfMeasureId == request.UnitOfMeasureId && 
                            Isdup = db.UOMforCustomerAndVendor.Any(x => x.UnitOfMeasureName.ToLower() == request.UnitOfMeasureName.ToLower() && x.PriceListTypeId == request.PriceListTypeId && (request.PriceListTypeId == 1 ? (x.CustomerId == item || x.CustomerId == null) : (x.VendorId == item || x.VendorId == null)) && x.Status != (int)StatusEnum.Deleted);

                        //Isdup = db.UOMforCustomerAndVendor.Any(p => p.UnitOfMeasureId == request.UnitOfMeasureId && p.NoOfBaseUnitOfMeasure == request.NoOfBaseUnitOfMeasure && (request.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer ? p.CustomerId == item : p.VendorId == item) && p.Status != (int)StatusEnum.Deleted);
                        if (!Isdup)
                        {
                            UOMforCustomerAndVendor uOMforCustomerAndVendor;
                            if (request.Id != Guid.Empty)//Update
                            {
                                uOMforCustomerAndVendor = db.UOMforCustomerAndVendor.FirstOrDefault(p => p.Id == request.Id);
                                uOMforCustomerAndVendor.UpdatedBy = request.UpdatedBy;
                                uOMforCustomerAndVendor.UpdatedDate = DateTime.UtcNow;
                                db.Entry(uOMforCustomerAndVendor).State = EntityState.Modified;
                            }
                            else //Insert
                            {
                                uOMforCustomerAndVendor = new UOMforCustomerAndVendor
                                {
                                    Id = Guid.NewGuid(),
                                    CreatedBy = request.CreatedBy,
                                    CreatedDate = DateTime.UtcNow,
                                    Status = (int)StatusEnum.Active
                                };
                                db.UOMforCustomerAndVendor.Add(uOMforCustomerAndVendor);
                            }
                            uOMforCustomerAndVendor.MeasureTypeId = request.MeasureTypeId;
                            uOMforCustomerAndVendor.BaseUnitOfMeasureId = request.BaseUnitOfMeasureId;
                            uOMforCustomerAndVendor.UnitOfMeasureName = request.UnitOfMeasureName;
                            //uOMforCustomerAndVendor.UnitOfMeasureId = request.UnitOfMeasureId;
                            uOMforCustomerAndVendor.NoOfBaseUnitOfMeasure = request.NoOfBaseUnitOfMeasure;
                            uOMforCustomerAndVendor.PriceListTypeId = request.PriceListTypeId;
                            if (item == -1) //All
                            {
                                uOMforCustomerAndVendor.CustomerId = null;
                                uOMforCustomerAndVendor.VendorId = null;
                            }
                            else
                            {
                                if (request.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer)
                                    uOMforCustomerAndVendor.CustomerId = item;
                                else
                                    uOMforCustomerAndVendor.VendorId = item;
                            }
                            uOMforCustomerAndVendor.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                            uOMforCustomerAndVendor.ApprovedBy = request.ApprovedBy;
                            uOMforCustomerAndVendor.RejectReason = request.RejectReason;
                            db.SaveChanges();
                        }
                        else
                        {
                            duplicateRecordCount++;
                        }
                    }
                }
                if (duplicateRecordCount > 0)
                {
                    string priceListType = request.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer ? "customer" : request.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor ? "vendor" : "asset";
                    response.Message = $"Unit of measure with the same name already exists for all {priceListType} or an individual {priceListType}.";
                    response.Code = (int)HttpStatusCode.Conflict;
                    //if (request.CustomerIdOrVendorIds.Count > 0)
                    //response.Message = $"{duplicateRecordCount} Records {CommonString.AlreadyExist}. So can't inserted. Other UOM for Customer & Vendor {CommonString.SaveMsg}";
                    //else
                    //    response.Message = $"{duplicateRecordCount} Records {CommonString.AlreadyExist}. So can't inserted.";

                }
                else
                    response.Message = $"Unit of measure {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo SaveUOMforCustomerAndVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Unit of measure {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteUOMforCustomerAndVendor(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UOMforCustomerAndVendor uomForCustomerAndVendor = db.UOMforCustomerAndVendor.FirstOrDefault(p => p.Id == id);
                if (uomForCustomerAndVendor != null)
                {
                    uomForCustomerAndVendor.Status = (int)StatusEnum.Deleted;
                    db.Entry(uomForCustomerAndVendor).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Unit of measure {CommonString.DeleteMsg}";
                    response.Data = uomForCustomerAndVendor.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo DeleteUnitOfMeasure - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Unit of measure {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public UOMforCustomerAndVendorViewModel Add()
        {
            try
            {
                List<SelectListItem> priceListType = new List<SelectListItem>
                    {
                            new SelectListItem{ Text="Customer", Value = "1" },
                            new SelectListItem{ Text="Vendor", Value = "2" },
                            new SelectListItem{ Text="Asset", Value = "3" },
                    };
                UOMforCustomerAndVendorViewModel uomForCustomerAndVendorViewModel = new UOMforCustomerAndVendorViewModel
                {
                    ListOfPriceListType = priceListType,
                    ListOfMeasureType = (from atm in db.UnitOfMeasureTypeMaster
                                         where atm.Status == (int)StatusEnum.Active
                                         orderby atm.MeasureTypeName
                                         select new SelectListItem()
                                         {
                                             Text = atm.MeasureTypeName,
                                             Value = atm.MeasureTypeId.ToString(),
                                         }).ToList(),
                    //ListOfUnitOfMeasure = (from atm in db.UnitOfMeasureMaster
                    //                       where atm.Status == (int)StatusEnum.Active
                    //                       orderby atm.UnitOfMeasureName
                    //                       select new SelectListItem()
                    //                       {
                    //                           Text = atm.UnitOfMeasureName,
                    //                           Value = atm.UnitOfMeasureId.ToString(),
                    //                       }).ToList()
                };
                return uomForCustomerAndVendorViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == adminUserId
                                              select new UserModel
                                              {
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
                UOMforCustomerAndVendor uomForCustomerAndVendor = db.UOMforCustomerAndVendor.FirstOrDefault(p => p.Id == request.Id);
                if (uomForCustomerAndVendor != null)
                {
                    uomForCustomerAndVendor.ApprovedBy = userRequiredInfo.FullName;
                    uomForCustomerAndVendor.ApprovedStatus = request.ApprovedStatus;
                    uomForCustomerAndVendor.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                    uomForCustomerAndVendor.UpdatedBy = adminUserId;
                    uomForCustomerAndVendor.UpdatedDate = DateTime.UtcNow;
                    db.Entry(uomForCustomerAndVendor).State = EntityState.Modified;

                    db.SaveChanges();
                    response.Message = $"Unit of measure Status changed to {approvedStatusText} successfully.";

                    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\UnitofMeasure.html";
                    string readdata = File.ReadAllText(path);
                    var body = "";
                    string replaceReason = Regex.Replace(readdata, "@UnitofMeasure_Review", approvedStatusText);

                    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                    {
                        var approved = " The Unit of Measure <b>" + uomForCustomerAndVendor.UnitOfMeasureName + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);
                    }
                    else
                    {
                        string rejectReason = request.RejectReason;
                        var rejected = " The Unit of Measure <b>" + uomForCustomerAndVendor.UnitOfMeasureName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                    }

                    string subject = "Unit of Measure Review";
                    var review = db.EmailNoticeRecipients.Where(p => p.Action == "UnitofMeasure").Select(p => p.Emails).FirstOrDefault();
                    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                    //SendEmail(review, subject, body, "Rogue Energy Service");
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the Unit of measure";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel FillCustomerOrVendor(int priceListId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SelectListItem defaultAllOption = new SelectListItem
                {
                    Text = "All",
                    Value = "-1"
                };
                List<SelectListItem> listOfCusomerOrVendorName = new List<SelectListItem>();
                if (priceListId == (int)UOMPriceListTypeEnum.Customer)//Customer
                {
                    listOfCusomerOrVendorName = (from p in db.Customer
                                                 where p.Status == (int)StatusEnum.Active
                                                 orderby p.CustomerName
                                                 select new SelectListItem()
                                                 {
                                                     Text = p.CustomerName,
                                                     Value = p.CustomerId.ToString(),
                                                 }).ToList();
                    if (listOfCusomerOrVendorName == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        listOfCusomerOrVendorName.Insert(0, defaultAllOption);
                        response.Data = listOfCusomerOrVendorName;
                        response.Message = "FillCustomerOrVendor Success.";
                    }
                }
                else //Vendor
                {
                    listOfCusomerOrVendorName = (from p in db.VendorMaster
                                                 where p.Status == (int)StatusEnum.Active
                                                 && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 orderby p.VendorName
                                                 select new SelectListItem()
                                                 {
                                                     Text = p.VendorName,
                                                     Value = p.Id.ToString(),
                                                 }).ToList();
                    if (listOfCusomerOrVendorName == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        listOfCusomerOrVendorName.Insert(0, defaultAllOption);
                        response.Data = listOfCusomerOrVendorName;
                        response.Message = "FillCustomerOrVendor Success.";
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo FillCustomerOrVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillCustomerOrVendor failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }


        public ApiResponseModel UOMNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from uomcv in db.UOMforCustomerAndVendor
                                    where uomcv.Status != (int)StatusEnum.Deleted
                                    orderby uomcv.UnitOfMeasureName
                                    select new SelectListItem()
                                    {
                                        Text = uomcv.UnitOfMeasureName,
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
                    response.Message = "UOMNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo UOMNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UOMNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel UOMTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from uomcv in db.UOMforCustomerAndVendor
                                    join uommt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uommt.MeasureTypeId
                                    where uomcv.Status != (int)StatusEnum.Deleted
                                    orderby uommt.MeasureTypeName
                                    select new SelectListItem()
                                    {
                                        Text = uommt.MeasureTypeName,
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
                    response.Message = "UOMTypeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo UOMTypeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UOMTypeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel BaseUOMTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from uomcv in db.UOMforCustomerAndVendor
                                    join buom in db.BaseUnitOfMeasureMaster on uomcv.BaseUnitOfMeasureId equals buom.BaseUnitOfMeasureId
                                    where uomcv.Status != (int)StatusEnum.Deleted
                                    orderby buom.BaseUnitName
                                    select new SelectListItem()
                                    {
                                        Text = buom.BaseUnitName,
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
                    response.Message = "BaseUOMTypeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo BaseUOMTypeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BaseUOMTypeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel UOMPriceListTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from uomcv in db.UOMforCustomerAndVendor
                                    where uomcv.Status != (int)StatusEnum.Deleted
                                    orderby uomcv.UnitOfMeasureName
                                    select new SelectListItem()
                                    {
                                        Text = uomcv.PriceListTypeId == 1 ? "Customer" : uomcv.PriceListTypeId == 2 ? "Vendor" : "Asset",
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
                    response.Message = "UOMPriceListTypeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo UOMPriceListTypeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UOMPriceListTypeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel UOMCompanyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from uomcv in db.UOMforCustomerAndVendor
                                    join uommt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uommt.MeasureTypeId
                                    join cst in db.Customer on uomcv.CustomerId equals cst.CustomerId into cstGroup
                                    from cst in cstGroup.DefaultIfEmpty()
                                    join vm in db.VendorMaster on uomcv.VendorId equals vm.Id into vmGroup
                                    from vm in vmGroup.DefaultIfEmpty()
                                    where uomcv.Status != (int)StatusEnum.Deleted
                                    orderby uomcv.CreatedDate
                                    select new SelectListItem()
                                    {
                                        Text = uomcv.CustomerId == null && uomcv.VendorId == null && uomcv.PriceListTypeId != 3 ? "All" : uomcv.PriceListTypeId == 1 ? cst.CustomerName : uomcv.PriceListTypeId == 2 ? vm.VendorName : "-",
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
                    response.Message = "UOMCompanyNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UOMforCustomerAndVendorRepo UOMCompanyNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UOMCompanyNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
