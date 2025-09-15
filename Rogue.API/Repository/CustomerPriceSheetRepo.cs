using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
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
using System.Reflection;

namespace Rogue.API.Repository
{
    public interface ICustomerPriceSheetRepo
    {
        /// <summary>
        /// Get all customer price sheet detail from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomerPriceSheetDetail(SearchRequestModel searchRequest);

        /// <summary>
        /// Get customer price sheet by perticular customer id from database.
        /// </summary>
        /// <param name="customerID">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomerPriceSheet(long customerID);

        /// <summary>
        /// Get customer price sheet detail by perticular customer price sheet detail id from database.
        /// </summary>
        /// <param name="id">The CustomerPriceSheetDetail identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomerPriceSheetDetail(Guid id);

        /// <summary>
        /// Insert or update customer price sheet in database.
        /// </summary>
        /// <param name="request"><see cref="CustomerPriceSheetViewModel"/>The CustomerPriceSheet model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveCustomerPriceSheet(CustomerPriceSheetViewModel request);

        /// <summary>
        /// Insert or update customer price sheet detail in database.
        /// </summary>
        /// <param name="request"><see cref="CustomerPriceSheetDetailViewModel"/>The CustomerPriceSheetDetail model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveCustomerPriceSheetDetail(CustomerPriceSheetDetailViewModel request, Guid currentUserId, string changesMadeBy);

        /// <summary>
        /// Get dropdown list data based customer
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="CustomerPriceSheetDetailViewModel"/> object.
        /// </returns>
        CustomerPriceSheetDetailViewModel AddCustomerPriceSheetDetail(long customerId);

        /// <summary>
        /// Get employee rate based on customerId,employeeId etc..
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="employeeId">The Employee identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM Customer and Vendor identifier.</param>
        /// <param name="qty">Quantity.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeRates(long customerId, Guid employeeId, Guid UOMForCustomerAndVendorId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId);

        /// <summary>
        /// Get item rates based on customerId,itemCodeId etc..
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="itemCodeId">The Item Code identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM Customer and Vendor identifier.</param>
        /// <param name="qty">Quantity.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease Location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <param name="purchaseOrderId">The Purchase Order identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemRates(long customerId, Guid itemCodeId, Guid UOMForCustomerAndVendorId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid purchaseOrderId);

        /// <summary>
        /// Get item rates for employee
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="employeeTitleId">The Employee Title identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM Customer and Vendor identifier.</param>
        /// <param name="qty">Quantity.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <param name="UserId">The User identifier.</param>
        /// <param name="IsProjectMarkup">This is flag for project is markup or not.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemRatesForEmployee(long customerId, long? subCustomerId, Guid employeeTitleId, Guid UOMForCustomerAndVendorId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid UserId,
            bool IsProjectMarkup);

        /// <summary>
        /// Change customer price sheet status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeCustomerPriceSheetDetailApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Delete customer price sheet detail by perticular customer price sheet detail id from database.
        /// </summary>
        /// <param name="id">The AFENumber identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteCustomerPriceSheetDetail(Guid id);

        /// <summary>
        /// Get asset rate based on customerId,assignAssetId etc..
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM Customer and Vendor identifier.</param>
        /// <param name="qty">Quontity.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Lease Location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAssetRates(long customerId, Guid assignAssetId, Guid UOMForCustomerAndVendorId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId);

        /// <summary>
        /// Get tax percentage based on customerId,jobClassTypeId etc..
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="jobClassTypeId">The Job Class identifier.</param>
        /// <param name="leaseLocationId">The Lease Location identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        decimal GetTaxPercentage(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId);

        /// <summary>
        /// Get list Unit Of Measure
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="isEmployeeCategory">This is flag true false for employee category</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillUnitofMeasure(long customerId, bool isEmployeeCategory);

        /// <summary>
        /// This is use for grid column item code dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CPSItemCodeFilter(long customerId);

        /// <summary>
        /// This is use for grid column Item description dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CPSItemDescFilter(long customerId);

        /// <summary>
        /// This is use for grid column item category dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CPSItemCategoryFilter(long customerId);

        /// <summary>
        /// This is use for grid column item class dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CPSItemClassFilter(long customerId);

        /// <summary>
        /// This is use for grid column UOM dropdown filter
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CPSUOMFilter(long customerId);

        /// <summary>
        /// Import holidays list  from excel.
        /// </summary>
        /// <param name="request"><see cref="CustomerPriceSheetDetailListViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ImportExcelSave(CustomerPriceSheetImportModel request, Guid adminUserId);

        ApiResponseModel GetItems(long customerId, string searchTerm = "", int page = 1, int pageSize = 25);
        ApiResponseModel GetHistoryOfCustomerPriceSheet(Guid customerPriceSheetDetailId);
        ApiResponseModel SeedEmployeeTitleItemCodeMappings();

    }

    public class CustomerPriceSheetRepo : ICustomerPriceSheetRepo
    {
        private readonly ILogger<CustomerPriceSheetRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;


        public CustomerPriceSheetRepo(ILogger<CustomerPriceSheetRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests)
        {
            _logger = logger;
            db = _db;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;

        }

        public ApiResponseModel GetAllCustomerPriceSheetDetail(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                CustomerPriceSheetDetailListViewModelData customerPriceSheetDetailListViewModelData = new CustomerPriceSheetDetailListViewModelData();
                bool isSub = db.Customer.Where(c => c.CustomerId == searchRequest.CustomerId).Select(c => c.IsSubCustomer).FirstOrDefault();
                if (!isSub)
                {
                    IQueryable<CustomerPriceSheetDetailListViewModel> customerPriceSheetDetailListViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                                                                               join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                                                                                               join ic in db.ItemCategory on cpd.ItemCategoryId equals ic.ItemCategoryId into aa
                                                                                                               from ic in aa.DefaultIfEmpty()
                                                                                                               join cls in db.ItemClass on cpd.ItemClassId equals cls.ItemClassId into bb
                                                                                                               from cls in bb.DefaultIfEmpty()
                                                                                                               join itm in db.ItemCode on cpd.ItemCodeId equals itm.ItemCodeId
                                                                                                               join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                                                                               //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                                                                               where cpd.IsDeleted == false
                                                                                                               && cp.CustomerId == searchRequest.CustomerId
                                                                                                               orderby cpd.ApprovedStatus
                                                                                                               select new CustomerPriceSheetDetailListViewModel()
                                                                                                               {
                                                                                                                   Id = cpd.Id,
                                                                                                                   CustomerPriceSheetId = cpd.CustomerPriceSheetId,
                                                                                                                   ItemCode = itm.ItemCodeName,
                                                                                                                   ItemCodeName = itm.ItemName,
                                                                                                                   ItemCodeId = cpd.ItemCodeId,
                                                                                                                   //ItemDescription = itm.ItemDescription,
                                                                                                                   ////ItemCategoryName = ic.ItemCategoryName,
                                                                                                                   //FullyQualifiedCategoryName = ic.FullyQualifiedCategoryName,
                                                                                                                   //ItemClassName = cls.ItemClassName,
                                                                                                                   UnitOfMeasureName = uomcv.UnitOfMeasureName,
                                                                                                                   Price = cpd.Price,
                                                                                                                   NewPrice = cpd.NewPrice,
                                                                                                                   Taxable = cpd.Taxable,
                                                                                                                   ApprovedStatus = cpd.ApprovedStatus,
                                                                                                                   ApprovedBy = cpd.ApprovedBy,
                                                                                                                   RejectReason = cpd.RejectReason ?? "",
                                                                                                                   IsDeleted = cpd.IsDeleted,
                                                                                                               });

                        if (!string.IsNullOrEmpty(searchRequest.searchText))
                        {
                            string searchTextLower = searchRequest.searchText.ToLower();
                            customerPriceSheetDetailListViewModel = customerPriceSheetDetailListViewModel.Where(e =>
                                                            e.ItemCodeName.ToLower().Contains(searchTextLower) ||
                                                            //e.ItemDescription.ToLower().Contains(searchTextLower) ||
                                                            //e.ItemCategoryName.ToLower().Contains(searchTextLower) ||
                                                            e.FullyQualifiedCategoryName.ToLower().Contains(searchTextLower) ||
                                                            //e.ItemClassName.ToLower().Contains(searchTextLower) ||
                                                            e.UnitOfMeasureName.ToLower().Contains(searchTextLower) ||
                                                           e.Price.ToString().Contains(searchTextLower)
                            //(e.ApprovedStatus != null && e.ApprovedStatus.ToString().Contains(searchTextLower)) ||
                            //(e.RejectReason != null && e.ApprovedStatusText.ToString().Contains(searchTextLower)) 
                            //(e.RejectReason != null && e.RejectReason.ToString().Contains(searchTextLower)) 
                            //(e.ApprovedBy != null && e.ApprovedBy.ToString().Contains(searchTextLower))
                            );
                        }
                        customerPriceSheetDetailListViewModel = customerPriceSheetDetailListViewModel.ApplyFiltering(searchRequest.request.Filters);
                        customerPriceSheetDetailListViewModelData.Total = customerPriceSheetDetailListViewModel.Count();
                        customerPriceSheetDetailListViewModel = customerPriceSheetDetailListViewModel.ApplySorting(searchRequest.request.Sorts);
                        customerPriceSheetDetailListViewModel = customerPriceSheetDetailListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                        customerPriceSheetDetailListViewModelData.Data = customerPriceSheetDetailListViewModel.ToList();

                        //foreach (var item in customerPriceSheetDetailListViewModelData.Data)
                        //{
                        //    item.ItemCategoryName = GetRecursiveCategoryNames(item.ItemCategoryId);
                        //}

                        response.Data = customerPriceSheetDetailListViewModelData;
                }
                else
                {
                    var customerName = db.Customer.Where(c => c.CustomerId == searchRequest.CustomerId).Select(c => c.CustomerName).FirstOrDefault();
                    var itemCategoryId = db.ItemCategory.Where(c => c.ItemCategoryName == customerName).Select(c => c.ItemCategoryId).FirstOrDefault();

					IQueryable<CustomerPriceSheetDetailListViewModel> customerPriceSheetDetailListViewModel = (from cpd in db.CustomerPriceSheetDetail
																											   join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
																											   join ic in db.ItemCategory on cpd.ItemCategoryId equals ic.ItemCategoryId into aa
																											   from ic in aa.DefaultIfEmpty()
																											   join cls in db.ItemClass on cpd.ItemClassId equals cls.ItemClassId into bb
																											   from cls in bb.DefaultIfEmpty()
																											   join itm in db.ItemCode on cpd.ItemCodeId equals itm.ItemCodeId
																											   join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
																											   //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
																											   where cpd.IsDeleted == false
                                                                                                               // && cpd.ItemCategoryId == itemCategoryId
																											   //&& itm.ParentItemCodeId == null
                                                                                                               && cp.CustomerId == searchRequest.CustomerId
																											   orderby cpd.ApprovedStatus
																											   select new CustomerPriceSheetDetailListViewModel()
																											   {
																												   Id = cpd.Id,
																												   CustomerPriceSheetId = cpd.CustomerPriceSheetId,
																												   ItemCodeName = itm.ItemName,
																												   ItemCode = itm.ItemCodeName,
                                                                                                                   ItemCodeId = cpd.ItemCodeId,
																												   //ItemDescription = itm.ItemDescription,
																												   ////ItemCategoryName = ic.ItemCategoryName,
																												   //FullyQualifiedCategoryName = ic.FullyQualifiedCategoryName,
																												   //ItemClassName = cls.ItemClassName,
																												   UnitOfMeasureName = uomcv.UnitOfMeasureName,
																												   Price = cpd.Price,
																												   NewPrice = cpd.NewPrice,
																												   Taxable = cpd.Taxable,
																												   ApprovedStatus = cpd.ApprovedStatus,
																												   ApprovedBy = cpd.ApprovedBy,
																												   RejectReason = cpd.RejectReason ?? "",
																												   IsDeleted = cpd.IsDeleted,
																											   });

					if (!string.IsNullOrEmpty(searchRequest.searchText))
					{
						string searchTextLower = searchRequest.searchText.ToLower();
						customerPriceSheetDetailListViewModel = customerPriceSheetDetailListViewModel.Where(e =>
														e.ItemCodeName.ToLower().Contains(searchTextLower) ||
														//e.ItemDescription.ToLower().Contains(searchTextLower) ||
														//e.ItemCategoryName.ToLower().Contains(searchTextLower) ||
														e.FullyQualifiedCategoryName.ToLower().Contains(searchTextLower) ||
														//e.ItemClassName.ToLower().Contains(searchTextLower) ||
														e.UnitOfMeasureName.ToLower().Contains(searchTextLower) ||
													   e.Price.ToString().Contains(searchTextLower)
						//(e.ApprovedStatus != null && e.ApprovedStatus.ToString().Contains(searchTextLower)) ||
						//(e.RejectReason != null && e.ApprovedStatusText.ToString().Contains(searchTextLower)) 
						//(e.RejectReason != null && e.RejectReason.ToString().Contains(searchTextLower)) 
						//(e.ApprovedBy != null && e.ApprovedBy.ToString().Contains(searchTextLower))
						);
					}
					customerPriceSheetDetailListViewModel = customerPriceSheetDetailListViewModel.ApplyFiltering(searchRequest.request.Filters);
					customerPriceSheetDetailListViewModelData.Total = customerPriceSheetDetailListViewModel.Count();
					customerPriceSheetDetailListViewModel = customerPriceSheetDetailListViewModel.ApplySorting(searchRequest.request.Sorts);
					customerPriceSheetDetailListViewModel = customerPriceSheetDetailListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
					customerPriceSheetDetailListViewModelData.Data = customerPriceSheetDetailListViewModel.ToList();

					//foreach (var item in customerPriceSheetDetailListViewModelData.Data)
					//{
					//    item.ItemCategoryName = GetRecursiveCategoryNames(item.ItemCategoryId);
					//}

					response.Data = customerPriceSheetDetailListViewModelData;

				}
				return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo GetCustomerPriceSheetDetails - {ex}");
                return null;
            }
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

        public ApiResponseModel GetCustomerPriceSheet(long customerID) //For Add / Edit in Main Customer Pricesheet
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerPriceSheetViewModel customerPriceSheetViewModel = (from cps in db.CustomerPriceSheet
                                                                           where cps.CustomerId == customerID
                                                                           select new CustomerPriceSheetViewModel()
                                                                           {
                                                                               CustomerPriceSheetId = cps.CustomerPriceSheetId,
                                                                               CustomerId = cps.CustomerId,
                                                                               MarkUpPercentage = cps.MarkUpPercentage,
                                                                               Status = cps.Status,
                                                                               CreatedBy = cps.CreatedBy,
                                                                               CreatedDate = cps.CreatedDate,
                                                                               UpdatedBy = cps.UpdatedBy,
                                                                               UpdatedDate = cps.UpdatedDate
                                                                           }).FirstOrDefault();
                if (customerPriceSheetViewModel != null)
                {

                    #region Employee Title Default 0 Rate Value 

                    //List<EmployeeTitlesRateViewModel> employeeTitlesDefaultRateList = new List<EmployeeTitlesRateViewModel>();
                    //var empTitleList = db.EmployeeTitle.Where(p => p.Status != (int)StatusEnum.Deleted);
                    //foreach (var emp in empTitleList)
                    //{
                    //    var employeeTitlesRateViewModels = customerPriceSheetViewModel.EmployeeTitlesRateViewModels.Where(p => p.EmployeeTitleId == emp.EmployeeTitleId).FirstOrDefault();
                    //    if (employeeTitlesRateViewModels == null)
                    //    {
                    //        EmployeeTitlesRateViewModel defaultModel = new EmployeeTitlesRateViewModel
                    //        {
                    //            EmployeeTitleId = emp.EmployeeTitleId,
                    //            EmployeeTitleName = emp.EmployeeTitleName,
                    //            OvertimeRate = 0,
                    //            Rate = 0
                    //        };
                    //        employeeTitlesDefaultRateList.Add(defaultModel);
                    //    }
                    //}
                    //customerPriceSheetViewModel.EmployeeTitlesRateViewModels.AddRange(employeeTitlesDefaultRateList);
                    #endregion

                    #region Fleet Default 0 Rate Value

                    //List<FleetRateViewModel> fleetDefaultRateList = new List<FleetRateViewModel>();
                    //var fleetList = (from fl in db.Fleet
                    //                 join u in db.Users on fl.UserId equals u.ID into bb
                    //                 from usr in bb.DefaultIfEmpty()
                    //                 where fl.Status != (int)StatusEnum.Deleted
                    //                 select new FleetRateViewModel()
                    //                 {
                    //                     FleetId = fl.FleetId,
                    //                     FleetName = fl.FleetName,
                    //                     EmployeeName = usr.FirstName + ' ' + usr.LastName,
                    //                     EmployeeId = usr.ID,
                    //                 }).ToList();
                    //foreach (var item in fleetList)
                    //{
                    //    var fleetRateViewModels = customerPriceSheetViewModel.FleetRateViewModels.Where(p => p.FleetId == item.FleetId).FirstOrDefault();
                    //    if (fleetRateViewModels == null)
                    //    {
                    //        FleetRateViewModel defaultModel = new FleetRateViewModel
                    //        {
                    //            FleetId = item.FleetId,
                    //            FleetName = item.FleetName,
                    //            EmployeeName = item.EmployeeName,
                    //            Rate = 0
                    //        };
                    //        fleetDefaultRateList.Add(defaultModel);
                    //    }
                    //}
                    //customerPriceSheetViewModel.FleetRateViewModels.AddRange(fleetDefaultRateList);

                    #endregion

                }
                else   //Add Mode    
                {
                    customerPriceSheetViewModel = new CustomerPriceSheetViewModel
                    {
                        MarkUpPercentage = 0
                    };
                }

                CustomerViewModel customerViewModel = (from cst in db.Customer
                                                       join a in db.StateMaster on cst.StateId equals a.StateId into aa
                                                       from sm in aa.DefaultIfEmpty()
                                                       join b in db.CountyMaster on cst.CountyId equals b.CountyId into bb
                                                       from counm in bb.DefaultIfEmpty()
                                                       join c in db.CityMaster on cst.CityId equals c.CityId into cc
                                                       from cm in cc.DefaultIfEmpty()
                                                       where cst.Status != (int)StatusEnum.Deleted
                                                       && cst.CustomerId == customerID
                                                       select new CustomerViewModel()
                                                       {
                                                           CustomerName = cst.CustomerName,
                                                           CustomerId = cst.CustomerId,
                                                           Phone = cst.Phone,
                                                           Email = cst.Email,
                                                           Address = cst.Address,
                                                           City = cm.CityName,
                                                           State = sm.StateName,
                                                           County = counm.CountyName,
                                                           ZipCode = cst.ZipCode
                                                       }).FirstOrDefault();
                if (customerViewModel != null)
                {
                    customerPriceSheetViewModel.CustomerName = customerViewModel.CustomerName;
                    customerPriceSheetViewModel.CustomerId = customerViewModel.CustomerId;
                    customerPriceSheetViewModel.Phone = customerViewModel.Phone;
                    customerPriceSheetViewModel.Email = customerViewModel.Email;
                    customerPriceSheetViewModel.Address = customerViewModel.Address;
                    customerPriceSheetViewModel.City = customerViewModel.City;
                    customerPriceSheetViewModel.State = customerViewModel.State;
                    customerPriceSheetViewModel.Country = customerViewModel.County;
                    customerPriceSheetViewModel.ZipCode = customerViewModel.ZipCode;
                }
                response.Data = customerPriceSheetViewModel;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo GetCustomerPriceSheet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomerPriceSheet get detail failed.";
                return response;
            }
        }

        public ApiResponseModel SaveCustomerPriceSheet(CustomerPriceSheetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerPriceSheet customerPriceSheet;
                customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerId == request.CustomerId);
                if (customerPriceSheet != null) //Update
                {
                    customerPriceSheet.UpdatedBy = request.UpdatedBy;
                    customerPriceSheet.UpdatedDate = request.UpdatedDate;
                    db.Entry(customerPriceSheet).State = EntityState.Modified;
                }
                else //Insert
                {
                    customerPriceSheet = new CustomerPriceSheet
                    {
                        CustomerPriceSheetId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.CustomerPriceSheet.Add(customerPriceSheet);
                }
                customerPriceSheet.CustomerId = request.CustomerId;
                customerPriceSheet.MarkUpPercentage = request.MarkUpPercentage;
                db.SaveChanges();
                UpdateDraftJobTicketByCustomerMarkUp(customerPriceSheet.CustomerId, customerPriceSheet.MarkUpPercentage);
                response.Message = $"Customer PriceSheet {CommonString.SaveMsg}";
                response.Data = customerPriceSheet.CustomerPriceSheetId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo SaveCustomerPriceSheet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Customer PriceSheet {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        private void UpdateDraftJobTicketByCustomerMarkUp(long customerId, decimal markUpPercentage)
        {
            Decimal MarkUpPercentage = 0;
            bool IsCheckInProject = false;
            var jobTicketList = db.JobTicket.Where(p => p.CustomerId == customerId && p.ApprovedStatus == (int)ApprovedStatusEnum.Draft).ToList();
            if (jobTicketList.Any())
            {
                foreach (var item in jobTicketList)
                {
                    //For Fleet
                    var jtFleetList = (from jf in db.JobTicketFleetDetail
                                       where jf.JobTicketId == item.JobTicketId
                                       select jf).ToList();
                    foreach (var jtFleet in jtFleetList)
                    {
                        if (jtFleet.IsMarkUp)
                        {
                            if (markUpPercentage != null)
                            {
                                MarkUpPercentage = markUpPercentage;
                            }
                            var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == jtFleet.PurchaseOrderId)?.VendorId;
                            if (vendorId != null)
                            {
                                var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == jtFleet.FleetId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                                var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == item.BillingTypeId)?.BilingTypeName;
                                if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                                {
                                    IsCheckInProject = true;
                                }
                                var purchaseOrderDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.PurchaseOrderId == jtFleet.PurchaseOrderId && p.ItemCodeId == jtFleet.FleetId);
                                if (purchaseOrderDetail != null)
                                {
                                    if (item.ProjectId != null && IsCheckInProject)
                                    {
                                        var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == item.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                        if (!IsRateFromMarkup)
                                        {
                                            var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                            jtFleet.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                            jtFleet.TaxAmount = item.TaxPercentage > 0 ? ((jtFleet.Hours * jtFleet.Rate * item.TaxPercentage) / 100) : (jtFleet.Hours * jtFleet.Rate);
                                            jtFleet.Amount = jtFleet.IsTaxApply == true ? jtFleet.Hours * jtFleet.Rate + jtFleet.TaxAmount : jtFleet.Hours * jtFleet.Rate;
                                            jtFleet.MarkUpAmount = jtFleet.Rate;
                                        }
                                    }
                                    else
                                    {
                                        var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                        jtFleet.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                        jtFleet.TaxAmount = item.TaxPercentage > 0 ? ((jtFleet.Hours * jtFleet.Rate * item.TaxPercentage) / 100) : (jtFleet.Hours * jtFleet.Rate);
                                        jtFleet.Amount = jtFleet.IsTaxApply == true ? jtFleet.Hours * jtFleet.Rate + jtFleet.TaxAmount : jtFleet.Hours * jtFleet.Rate;
                                        jtFleet.MarkUpAmount = jtFleet.Rate;
                                    }
                                }
                            }
                        }
                    }

                    //For Equipment
                    var jtEquipmentList = (from jf in db.JobTicketEquipmentsDetail
                                           where jf.JobTicketId == item.JobTicketId
                                           select jf).ToList();
                    foreach (var jtEquipment in jtEquipmentList)
                    {
                        if (jtEquipment.IsMarkUp)
                        {
                            if (markUpPercentage != null)
                            {
                                MarkUpPercentage = markUpPercentage;
                            }
                            var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == jtEquipment.PurchaseOrderId)?.VendorId;
                            if (vendorId != null)
                            {
                                var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == jtEquipment.EquipmentId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                                var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == item.BillingTypeId)?.BilingTypeName;
                                if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                                {
                                    IsCheckInProject = true;
                                }
                                var purchaseOrderDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.PurchaseOrderId == jtEquipment.PurchaseOrderId && p.ItemCodeId == jtEquipment.EquipmentId);
                                if (purchaseOrderDetail != null)
                                {
                                    if (item.ProjectId != null && IsCheckInProject)
                                    {
                                        var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == item.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                        if (!IsRateFromMarkup)
                                        {
                                            var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                            jtEquipment.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                            jtEquipment.TaxAmount = item.TaxPercentage > 0 ? ((jtEquipment.Quantity * jtEquipment.Rate * item.TaxPercentage) / 100) : (jtEquipment.Quantity * jtEquipment.Rate);
                                            jtEquipment.Amount = jtEquipment.IsTaxApply == true ? jtEquipment.Quantity * jtEquipment.Rate + jtEquipment.TaxAmount : jtEquipment.Quantity * jtEquipment.Rate;
                                            jtEquipment.MarkUpAmount = jtEquipment.Rate;
                                        }
                                    }
                                    else
                                    {
                                        var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                        jtEquipment.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                        jtEquipment.TaxAmount = item.TaxPercentage > 0 ? ((jtEquipment.Quantity * jtEquipment.Rate * item.TaxPercentage) / 100) : (jtEquipment.Quantity * jtEquipment.Rate);
                                        jtEquipment.Amount = jtEquipment.IsTaxApply == true ? jtEquipment.Quantity * jtEquipment.Rate + jtEquipment.TaxAmount : jtEquipment.Quantity * jtEquipment.Rate;
                                        jtEquipment.MarkUpAmount = jtEquipment.Rate;
                                    }
                                }
                            }
                        }
                    }

                    //For Haul
                    var jtHaulList = (from jf in db.JobTicketHaulDetail
                                      where jf.JobTicketId == item.JobTicketId
                                      select jf).ToList();
                    foreach (var jtHaul in jtHaulList)
                    {
                        if (jtHaul.IsMarkUp)
                        {
                            if (markUpPercentage != null)
                            {
                                MarkUpPercentage = markUpPercentage;
                            }
                            var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == jtHaul.PurchaseOrderId)?.VendorId;
                            if (vendorId != null)
                            {
                                var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == jtHaul.HaulId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                                var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == item.BillingTypeId)?.BilingTypeName;
                                if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                                {
                                    IsCheckInProject = true;
                                }
                                var purchaseOrderDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.PurchaseOrderId == jtHaul.PurchaseOrderId && p.ItemCodeId == jtHaul.HaulId);
                                if (purchaseOrderDetail != null)
                                {
                                    if (item.ProjectId != null && IsCheckInProject)
                                    {
                                        var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == item.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                        if (!IsRateFromMarkup)
                                        {
                                            var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                            jtHaul.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                            jtHaul.TaxAmount = item.TaxPercentage > 0 ? ((jtHaul.Quantity * jtHaul.Rate * item.TaxPercentage) / 100) : (jtHaul.Quantity * jtHaul.Rate);
                                            jtHaul.Amount = jtHaul.IsTaxApply == true ? jtHaul.Quantity * jtHaul.Rate + jtHaul.TaxAmount : jtHaul.Quantity * jtHaul.Rate;
                                            jtHaul.MarkUpAmount = jtHaul.Rate;
                                        }
                                    }
                                    else
                                    {
                                        var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                        jtHaul.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                        jtHaul.TaxAmount = item.TaxPercentage > 0 ? ((jtHaul.Quantity * jtHaul.Rate * item.TaxPercentage) / 100) : (jtHaul.Quantity * jtHaul.Rate);
                                        jtHaul.Amount = jtHaul.IsTaxApply == true ? jtHaul.Quantity * jtHaul.Rate + jtHaul.TaxAmount : jtHaul.Quantity * jtHaul.Rate;
                                        jtHaul.MarkUpAmount = jtHaul.Rate;
                                    }
                                }
                            }
                        }
                    }

                    //For Service
                    var jtServiceList = (from jf in db.JobTicketServiceDetail
                                         where jf.JobTicketId == item.JobTicketId
                                         select jf).ToList();
                    foreach (var jtService in jtServiceList)
                    {
                        if (jtService.IsMarkUp)
                        {
                            if (markUpPercentage != null)
                            {
                                MarkUpPercentage = markUpPercentage;
                            }
                            var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == jtService.PurchaseOrderId)?.VendorId;
                            if (vendorId != null)
                            {
                                var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == jtService.ServiceId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                                var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == item.BillingTypeId)?.BilingTypeName;
                                if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                                {
                                    IsCheckInProject = true;
                                }
                                var purchaseOrderDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.PurchaseOrderId == jtService.PurchaseOrderId && p.ItemCodeId == jtService.ServiceId);
                                if (purchaseOrderDetail != null)
                                {
                                    if (item.ProjectId != null && IsCheckInProject)
                                    {
                                        var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == item.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                        if (!IsRateFromMarkup)
                                        {
                                            var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                            jtService.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                            jtService.TaxAmount = item.TaxPercentage > 0 ? ((jtService.Quantity * jtService.Rate * item.TaxPercentage) / 100) : (jtService.Quantity * jtService.Rate);
                                            jtService.Amount = jtService.IsTaxApply == true ? jtService.Quantity * jtService.Rate + jtService.TaxAmount : jtService.Quantity * jtService.Rate;
                                            jtService.MarkUpAmount = jtService.Rate;
                                        }
                                    }
                                    else
                                    {
                                        var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                        jtService.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                        jtService.TaxAmount = item.TaxPercentage > 0 ? ((jtService.Quantity * jtService.Rate * item.TaxPercentage) / 100) : (jtService.Quantity * jtService.Rate);
                                        jtService.Amount = jtService.IsTaxApply == true ? jtService.Quantity * jtService.Rate + jtService.TaxAmount : jtService.Quantity * jtService.Rate;
                                        jtService.MarkUpAmount = jtService.Rate;
                                    }
                                }
                            }
                        }
                    }

                    //For Material
                    var jtMaterialList = (from jf in db.JobTicketMaterialDetail
                                          where jf.JobTicketId == item.JobTicketId
                                          select jf).ToList();
                    foreach (var jtMaterial in jtMaterialList)
                    {
                        if (jtMaterial.IsMarkUp)
                        {
                            if (markUpPercentage != null)
                            {
                                MarkUpPercentage = markUpPercentage;
                            }
                            var vendorId = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == jtMaterial.PurchaseOrderId)?.VendorId;
                            if (vendorId != null)
                            {
                                var ItemTaxRatesDetail = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == jtMaterial.MaterialId && p.VendorId == vendorId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.TaxRatePercentage);
                                var billingTypeName = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == item.BillingTypeId)?.BilingTypeName;
                                if (billingTypeName != null && (billingTypeName.ToLower() == "bid" || billingTypeName.ToLower() == "changeorder"))
                                {
                                    IsCheckInProject = true;
                                }
                                var purchaseOrderDetail = db.PurchaseOrderDetail.FirstOrDefault(p => p.PurchaseOrderId == jtMaterial.PurchaseOrderId && p.ItemCodeId == jtMaterial.MaterialId);
                                if (purchaseOrderDetail != null)
                                {
                                    if (item.ProjectId != null && IsCheckInProject)
                                    {
                                        var IsRateFromMarkup = db.Project.FirstOrDefault(p => p.ProjectId == item.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved).IsRateFromMarkup;
                                        if (!IsRateFromMarkup)
                                        {
                                            var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                            jtMaterial.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                            jtMaterial.TaxAmount = item.TaxPercentage > 0 ? ((jtMaterial.Quantity * jtMaterial.Rate * item.TaxPercentage) / 100) : (jtMaterial.Quantity * jtMaterial.Rate);
                                            jtMaterial.Amount = jtMaterial.IsTaxApply == true ? jtMaterial.Quantity * jtMaterial.Rate + jtMaterial.TaxAmount : jtMaterial.Quantity * jtMaterial.Rate;
                                            jtMaterial.MarkUpAmount = jtMaterial.Rate;
                                        }
                                    }
                                    else
                                    {
                                        var PoAmountWithTax = purchaseOrderDetail.UnitPrice + ((purchaseOrderDetail.UnitPrice * ItemTaxRatesDetail) / 100);
                                        jtMaterial.Rate = PoAmountWithTax + ((PoAmountWithTax * MarkUpPercentage) / 100);
                                        jtMaterial.TaxAmount = item.TaxPercentage > 0 ? ((jtMaterial.Quantity * jtMaterial.Rate * item.TaxPercentage) / 100) : (jtMaterial.Quantity * jtMaterial.Rate);
                                        jtMaterial.Amount = jtMaterial.IsTaxApply == true ? jtMaterial.Quantity * jtMaterial.Rate + jtMaterial.TaxAmount : jtMaterial.Quantity * jtMaterial.Rate;
                                        jtMaterial.MarkUpAmount = jtMaterial.Rate;
                                    }
                                }
                            }
                        }
                    }

                    db.SaveChanges();
                    UpdateJobTicketsTotal(item.JobTicketId);
                }
            }
        }

        public ApiResponseModel SaveCustomerPriceSheetDetail(CustomerPriceSheetDetailViewModel request, Guid currentUserId, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool isPriceChanged = false;
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {

                    int Isdup = 0;
                    if (request.Id != Guid.Empty)
                    {
                        Isdup = (from cpd in db.CustomerPriceSheetDetail
                                 join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                 where cpd.IsDeleted == false && cp.CustomerId == request.CustomerId
                                 && cpd.ItemCodeId == request.ItemCodeId
                                 //&& cpd.ItemCategoryId == request.ItemCategoryId
                                 //&& cpd.ItemClassId == request.ItemClassId
                                 && cpd.UOMForCustomerAndVendorId == request.UOMForCustomerAndVendorId
                                 && cpd.Id != request.Id
                                 select cpd.Id).Count();
                    }
                    else
                    {
                        Isdup = (from cpd in db.CustomerPriceSheetDetail
                                 join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                 where cpd.IsDeleted == false && cp.CustomerId == request.CustomerId
                                 && cpd.ItemCodeId == request.ItemCodeId
                                 //&& cpd.ItemCategoryId == request.ItemCategoryId
                                 //&& cpd.ItemClassId == request.ItemClassId
                                 && cpd.UOMForCustomerAndVendorId == request.UOMForCustomerAndVendorId
                                 select cpd.Id).Count();
                    }
                    if (Isdup > 0)
                    {
                        response.Code = (int)HttpStatusCode.AlreadyReported;
                        response.Message = $"Record {CommonString.AlreadyExist}";
                        return response;
                    }

                    CustomerPriceSheetDetail customerPriceSheetDetail;
                    if (request.Id != Guid.Empty)//Update
                    {

                        customerPriceSheetDetail = db.CustomerPriceSheetDetail.FirstOrDefault(p => p.Id == request.Id);
                        if (customerPriceSheetDetail != null && customerPriceSheetDetail.Price != request.Price)
                        {
                            isPriceChanged = true;
                            var customerPriceSheetDetailHistory = new CustomerPriceSheetDetailHistory
                            {
                                Id = Guid.NewGuid(),
                                CustomerPriceSheetDetailId = customerPriceSheetDetail.Id,
                                ItemCategoryId = request.ItemCategoryId,
                                ItemClassId = request.ItemClassId,
                                ItemCodeId = request.ItemCodeId,
                                UOMForCustomerAndVendorId = request.UOMForCustomerAndVendorId,
                                Price = request.Price,
                                ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                                CreatedDate = DateTime.Now,
                                CreatedBy = currentUserId
                            };
                            db.CustomerPriceSheetDetailHistory.Add(customerPriceSheetDetailHistory);
                        }
                        customerPriceSheetDetail.NewPrice = request.Price;
                        db.Entry(customerPriceSheetDetail).State = EntityState.Modified;

                        CustomerPriceSheet customerPriceSheet;
                        customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerPriceSheetId == customerPriceSheetDetail.CustomerPriceSheetId);
                        customerPriceSheet.UpdatedDate = DateTime.Now;
                        customerPriceSheet.UpdatedBy = currentUserId;
                        db.Entry(customerPriceSheet).State = EntityState.Modified;

                    }
                    else //Insert
                    {
                        #region Insert In  CustomerPriceSheet
                        CustomerPriceSheet customerPriceSheet;
                        customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerId == request.CustomerId);
                        if (customerPriceSheet == null)
                        {
                            customerPriceSheet = new CustomerPriceSheet
                            {
                                CreatedBy = currentUserId,
                                CreatedDate = DateTime.UtcNow,
                                Status = (int)StatusEnum.Active,
                                MarkUpPercentage = 0,
                                CustomerId = request.CustomerId
                            };
                            db.CustomerPriceSheet.Add(customerPriceSheet);
                            db.SaveChanges();
                        }
                        #endregion


                        customerPriceSheetDetail = new CustomerPriceSheetDetail
                        {
                            Id = Guid.NewGuid(),
                            CustomerPriceSheetId = customerPriceSheet.CustomerPriceSheetId,
                            IsDeleted = false
                        };
                        customerPriceSheetDetail.Price = request.Price;

                        var customerPriceSheetDetailHistory = new CustomerPriceSheetDetailHistory
                        {
                            Id = Guid.NewGuid(),
                            CustomerPriceSheetDetailId = customerPriceSheetDetail.Id,
                            ItemCategoryId = request.ItemCategoryId,
                            ItemClassId = request.ItemClassId,
                            ItemCodeId = request.ItemCodeId,
                            UOMForCustomerAndVendorId = request.UOMForCustomerAndVendorId,
                            Price = request.Price,
                            ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                            CreatedDate = DateTime.Now,
                            CreatedBy = currentUserId
                        };
                        db.CustomerPriceSheetDetailHistory.Add(customerPriceSheetDetailHistory);
                        db.CustomerPriceSheetDetail.Add(customerPriceSheetDetail);
                    }
                    //customerPriceSheetDetail.ItemCategoryId = request.ItemCategoryId;
                    //customerPriceSheetDetail.ItemClassId = request.ItemClassId;
                    customerPriceSheetDetail.ItemCodeId = request.ItemCodeId;
                    customerPriceSheetDetail.UOMForCustomerAndVendorId = request.UOMForCustomerAndVendorId;
                    customerPriceSheetDetail.Taxable = request.Taxable;
                    ////if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    ////{
                    ////    customerPriceSheetDetail.ApprovedStatus = request.ApprovedStatus;
                    ////    User user = db.Users.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ID == currentUserId);
                    ////    if (user != null)
                    ////        customerPriceSheetDetail.ApprovedBy = user.FirstName + ' ' + user.LastName;
                    ////}
                    ////else
                    ////    customerPriceSheetDetail.ApprovedStatus = request.ApprovedStatus;

                    customerPriceSheetDetail.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    db.SaveChanges();

                    //Update JobTicket
                    if (isPriceChanged)
                    {
                        UpdateDraftJobTicketByUOMId(customerPriceSheetDetail.UOMForCustomerAndVendorId, customerPriceSheetDetail.ItemCodeId.Value, customerPriceSheetDetail.Price);
                    }
                    transaction.Commit();
                    response.Message = $"Customer PriceSheet Detail {CommonString.SaveMsg}";
                    response.Data = request.CustomerId;

                    var custprice = db.CustomerPriceSheet.FirstOrDefault(r => r.CustomerPriceSheetId == customerPriceSheetDetail.CustomerPriceSheetId);

                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.CustomerRateApproval, customerPriceSheetDetail.Id.ToString(), request.Id != Guid.Empty ? custprice.UpdatedBy.Value : custprice.CreatedBy, changesMadeBy, request.Id == Guid.Empty ? false : true);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"CustomerPriceSheetRepo SaveCustomerPriceSheetDetail - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Customer PriceSheet Detail {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo SaveCustomerPriceSheetDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Customer PriceSheet Detail {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        private void UpdateDraftJobTicketByUOMId(Guid id, Guid itemCodeId, decimal rate)
        {
            try
            {
                //For Employee
                decimal taxAmnt = 0;
                var jtEmployeeList = (from je in db.JobTicketEmployeeDetail
                                      join jt in db.JobTicket on je.JobTicketId equals jt.JobTicketId
                                      //join et in db.EmployeeTitle on je.EmployeeId equals et.EmployeeTitleId
                                      join et in db.EmployeeTitle on je.EmployeeTitleId equals et.EmployeeTitleId
                                      join i in db.ItemCode on et.EmployeeTitleName equals i.ItemDescription
                                      where je.UOMforCustomerAndVendorId == id && i.ItemCodeId == itemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                      let taxAmount = jt.TaxPercentage
                                      select new
                                      {
                                          JobTicketEmployeeDetail = je,
                                          Tax = taxAmount
                                      }).ToList();
                if (jtEmployeeList.Any())
                {
                    taxAmnt = jtEmployeeList.First().Tax;
                }
                if (jtEmployeeList != null && jtEmployeeList.Select(x => x.JobTicketEmployeeDetail).ToList().Count > 0)
                {
                    foreach (var item in jtEmployeeList.Select(x => x.JobTicketEmployeeDetail).ToList())
                    {
                        item.Rate = rate;
                        item.TaxAmount = taxAmnt > 0 ? ((item.Hours * rate * taxAmnt) / 100) : (item.Hours * rate);
                        item.Amount = item.IsTaxApply == true ? item.Hours * rate + item.TaxAmount : item.Hours * rate;
                        db.JobTicketEmployeeDetail.UpdateRange(jtEmployeeList.Select(x => x.JobTicketEmployeeDetail).ToList());
                        db.SaveChanges();
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }

                //For Fleet
                var jtFleetList = (from jf in db.JobTicketFleetDetail
                                   join jt in db.JobTicket on jf.JobTicketId equals jt.JobTicketId
                                   where jf.UOMforCustomerAndVendorId == id && jf.FleetId == itemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                   let taxAmount = jt.TaxPercentage
                                   select new
                                   {
                                       JobTicketFleetDetail = jf,
                                       Tax = taxAmount
                                   }).ToList();
                if (jtFleetList.Any())
                {
                    taxAmnt = jtFleetList.First().Tax;
                }
                if (jtFleetList != null && jtFleetList.Select(x => x.JobTicketFleetDetail).ToList().Count > 0)
                {
                    foreach (var item in jtFleetList.Select(x => x.JobTicketFleetDetail).ToList())
                    {
                        item.Rate = rate;
                        item.TaxAmount = taxAmnt > 0 ? ((item.Hours * rate * taxAmnt) / 100) : (item.Hours * rate);
                        item.Amount = item.IsTaxApply == true ? item.Hours * rate + item.TaxAmount : item.Hours * rate;
                        db.JobTicketFleetDetail.UpdateRange(jtFleetList.Select(x => x.JobTicketFleetDetail).ToList());
                        db.SaveChanges();
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }

                //For Equipment
                var jtEquipentList = (from jep in db.JobTicketEquipmentsDetail
                                      join jt in db.JobTicket on jep.JobTicketId equals jt.JobTicketId
                                      where jep.UOMforCustomerAndVendorId == id && jep.EquipmentId == itemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                      let taxAmount = jt.TaxPercentage
                                      select new
                                      {
                                          JobTicketEquipmentsDetail = jep,
                                          Tax = taxAmount
                                      }).ToList();
                if (jtEquipentList.Any())
                {
                    taxAmnt = jtEquipentList.First().Tax;
                }
                if (jtEquipentList != null && jtEquipentList.Select(x => x.JobTicketEquipmentsDetail).ToList().Count > 0)
                {
                    foreach (var item in jtEquipentList.Select(x => x.JobTicketEquipmentsDetail).ToList())
                    {
                        item.Rate = rate;
                        item.TaxAmount = taxAmnt > 0 ? ((item.Quantity * rate * taxAmnt) / 100) : (item.Quantity * rate);
                        item.Amount = item.IsTaxApply == true ? item.Quantity * rate + item.TaxAmount : item.Quantity * rate;
                        db.JobTicketEquipmentsDetail.UpdateRange(jtEquipentList.Select(x => x.JobTicketEquipmentsDetail).ToList());
                        db.SaveChanges();
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }

                //For Haul
                var jtHaulList = (from jh in db.JobTicketHaulDetail
                                  join jt in db.JobTicket on jh.JobTicketId equals jt.JobTicketId
                                  where jh.UOMforCustomerAndVendorId == id && jh.HaulId == itemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                  let taxAmount = jt.TaxPercentage
                                  select new
                                  {
                                      JobTicketHaulDetail = jh,
                                      Tax = taxAmount
                                  }).ToList();
                if (jtHaulList.Any())
                {
                    taxAmnt = jtHaulList.First().Tax;
                }
                if (jtHaulList != null && jtHaulList.Select(x => x.JobTicketHaulDetail).ToList().Count > 0)
                {
                    foreach (var item in jtHaulList.Select(x => x.JobTicketHaulDetail).ToList())
                    {
                        item.Rate = rate;
                        item.TaxAmount = taxAmnt > 0 ? ((item.Quantity * rate * taxAmnt) / 100) : (item.Quantity * rate);
                        item.Amount = item.IsTaxApply == true ? item.Quantity * rate + item.TaxAmount : item.Quantity * rate;
                        db.JobTicketHaulDetail.UpdateRange(jtHaulList.Select(x => x.JobTicketHaulDetail).ToList());
                        db.SaveChanges();
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }

                //For Service
                var jtServiceList = (from js in db.JobTicketServiceDetail
                                     join jt in db.JobTicket on js.JobTicketId equals jt.JobTicketId
                                     where js.UOMforCustomerAndVendorId == id && js.ServiceId == itemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                     let taxAmount = jt.TaxPercentage
                                     select new
                                     {
                                         JobTicketServiceDetail = js,
                                         Tax = taxAmount
                                     }).ToList();
                if (jtServiceList.Any())
                {
                    taxAmnt = jtServiceList.First().Tax;
                }
                if (jtServiceList != null && jtServiceList.Select(x => x.JobTicketServiceDetail).ToList().Count > 0)
                {
                    foreach (var item in jtServiceList.Select(x => x.JobTicketServiceDetail).ToList())
                    {
                        item.Rate = rate;
                        item.TaxAmount = taxAmnt > 0 ? ((item.Quantity * rate * taxAmnt) / 100) : (item.Quantity * rate);
                        item.Amount = item.IsTaxApply == true ? item.Quantity * rate + item.TaxAmount : item.Quantity * rate;
                        db.JobTicketServiceDetail.UpdateRange(jtServiceList.Select(x => x.JobTicketServiceDetail).ToList());
                        db.SaveChanges();
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }

                //For Material
                var jtMaterialList = (from jm in db.JobTicketMaterialDetail
                                      join jt in db.JobTicket on jm.JobTicketId equals jt.JobTicketId
                                      where jm.UOMforCustomerAndVendorId == id && jm.MaterialId == itemCodeId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Draft
                                      let taxAmount = jt.TaxPercentage
                                      select new
                                      {
                                          JobTicketMaterialDetail = jm,
                                          Tax = taxAmount
                                      }).ToList();
                if (jtMaterialList.Any())
                {
                    taxAmnt = jtMaterialList.First().Tax;
                }
                if (jtMaterialList != null && jtMaterialList.Select(x => x.JobTicketMaterialDetail).ToList().Count > 0)
                {
                    foreach (var item in jtMaterialList.Select(x => x.JobTicketMaterialDetail).ToList())
                    {
                        item.Rate = rate;
                        item.TaxAmount = taxAmnt > 0 ? ((item.Quantity * rate * taxAmnt) / 100) : (item.Quantity * rate);
                        item.Amount = item.IsTaxApply == true ? item.Quantity * rate + item.TaxAmount : item.Quantity * rate;
                        db.JobTicketMaterialDetail.UpdateRange(jtMaterialList.Select(x => x.JobTicketMaterialDetail).ToList());
                        db.SaveChanges();
                        UpdateJobTicketsTotal(item.JobTicketId);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void UpdateJobTicketsTotal(Guid jobTicketId)
        {
            JobTicket updateValue = db.JobTicket.FirstOrDefault(p => p.JobTicketId == jobTicketId);

            #region Update Tax Related Fields
            updateValue.EmployeeTotalTax = db.JobTicketEmployeeDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.ContractEmployeeTotalTax = db.JobTicketContractEmployee.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.FleetTotalTax = db.JobTicketFleetDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.EquipmentTotalTax = db.JobTicketEquipmentsDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.HaulTotalTax = db.JobTicketHaulDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.ServiceTotalTax = db.JobTicketServiceDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            updateValue.MaterialTotalTax = db.JobTicketMaterialDetail.Where(p => p.IsTaxApply == true && p.JobTicketId == jobTicketId).Sum(p => p.TaxAmount);
            decimal jobTicketTotalAmount = 0, totalJobTicketTax = 0;
            totalJobTicketTax = updateValue.EmployeeTotalTax + updateValue.ContractEmployeeTotalTax + updateValue.FleetTotalTax + updateValue.EquipmentTotalTax +
                               updateValue.HaulTotalTax + updateValue.ServiceTotalTax + updateValue.MaterialTotalTax;
            updateValue.TotalJobTicketTax = totalJobTicketTax;

            #endregion

            updateValue.EmployeeDetailTotalAmount = db.JobTicketEmployeeDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.ContractEmployeeTotalAmount = db.JobTicketContractEmployee.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.FleetDetailTotalAmount = db.JobTicketFleetDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.EquipmentsDetailTotalAmount = db.JobTicketEquipmentsDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.HaulDetailTotalAmount = db.JobTicketHaulDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.ServiceDetailTotalAmount = db.JobTicketServiceDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);
            updateValue.MaterialDetailTotalAmount = db.JobTicketMaterialDetail.Where(p => p.JobTicketId == jobTicketId).Sum(p => p.Amount);

            updateValue.PerDiemRequestTotalAmount = (from jtpdr in db.JobTicketPerDiemRequestDetail
                                                     join pdr in db.PerDiemRequest on jtpdr.PerDiemRequestId equals pdr.Id
                                                     where pdr.Status == (int)StatusEnum.Active
                                                     where jtpdr.JobTicketId == jobTicketId
                                                     select pdr.BillableRate).Sum();

            updateValue.MileageRequestTotalAmount = (from jtpdr in db.JobTicketEmployeeDetail
                                                     join mlgr in db.MileageRequest on jtpdr.MileageRequestId equals mlgr.Id
                                                     where mlgr.Status == (int)StatusEnum.Active
                                                     where jtpdr.JobTicketId == jobTicketId
                                                     select jtpdr.Amount).Sum();

            jobTicketTotalAmount = updateValue.EmployeeDetailTotalAmount + updateValue.ContractEmployeeTotalAmount + +updateValue.FleetDetailTotalAmount + updateValue.EquipmentsDetailTotalAmount +
                                   updateValue.HaulDetailTotalAmount + updateValue.ServiceDetailTotalAmount + updateValue.MaterialDetailTotalAmount + updateValue.PerDiemRequestTotalAmount;
            updateValue.TotalJobTicketAmount = jobTicketTotalAmount;
            db.JobTicket.Update(updateValue);
            db.SaveChanges();

        }

        public ApiResponseModel GetEmployeeRates(long customerId, Guid employeeId, Guid UOMForCustomerAndVendorId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Employee user = db.Employee.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ID == employeeId);
                CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                if (customerPriceSheet == null)
                {
                    string employeeTitleName = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == user.EmployeeTitleId)?.EmployeeTitleName;
                    #region For Web Providing Default Value
                    EmployeeTitlesRateViewModel employeeTitlesRateViewModel = new EmployeeTitlesRateViewModel
                    {
                        EmployeeTitleId = user.EmployeeTitleId ?? Guid.Empty,//EmployeeTitleId = user.EmployeeTitleId.HasValue ? user.EmployeeTitleId.Value : Guid.Empty,
                        EmployeeTitleName = employeeTitleName,
                        Rate = 0,
                    };
                    #endregion

                    response.Data = employeeTitlesRateViewModel;
                    return response;
                }

                decimal taxPercentage = GetTaxPercentage(customerId, jobClassTypeId, leaseLocationId, branchLocationId);

                EmployeeTitlesRateViewModel employeeTitleRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                                          join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                                                                          //where ic.IsAttachItemToEmployeeTitle == true
                                                                          join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                                          where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                          where cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                          && cpd.IsDeleted == false
                                                                          && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                                          //&& ic.EmployeeTitleId == user.EmployeeTitleId
                                                                          && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId
                                                                          select new EmployeeTitlesRateViewModel()
                                                                          {
                                                                              CustomerPriceSheetId = cpd.CustomerPriceSheetId,
                                                                              Rate = cpd.Price,
                                                                              IsTaxApply = cpd.Taxable == "Yes" ? true : false,
                                                                              TaxAmount = taxPercentage > 0 ? (cpd.Price * qty) * taxPercentage / 100 : 0
                                                                          }).FirstOrDefault();
                if (employeeTitleRateViewModel == null)
                {
                    string employeeTitleName = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == user.EmployeeTitleId)?.EmployeeTitleName;
                    #region For Web Providing Default Value
                    EmployeeTitlesRateViewModel employeeTitlesRateViewModel = new EmployeeTitlesRateViewModel
                    {
                        EmployeeTitleId = user.EmployeeTitleId ?? Guid.Empty,//  EmployeeTitleId = user.EmployeeTitleId.HasValue ? user.EmployeeTitleId.Value : Guid.Empty,
                        EmployeeTitleName = employeeTitleName,
                        Rate = 0,
                    };
                    #endregion

                    response.Data = employeeTitlesRateViewModel;
                }
                else
                {
                    string employeeTitleName = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == user.EmployeeTitleId)?.EmployeeTitleName;
                    employeeTitleRateViewModel.EmployeeTitleId = user.EmployeeTitleId ?? Guid.Empty;  // employeeTitleRateViewModel.EmployeeTitleId = user.EmployeeTitleId.HasValue ? user.EmployeeTitleId.Value : Guid.Empty;
                    employeeTitleRateViewModel.EmployeeTitleName = employeeTitleName;
                    response.Data = employeeTitleRateViewModel;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo GetEmployeeRates - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomerPriceSheet GetEmployeeRates failed.";
                return response;
            }
        }

        /// <summary>
        /// This method is Get The Rate For Equipment,Haul,Service & Material 
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="itemCodeId"></param>
        /// <returns></returns>
        /// 
        public ApiResponseModel GetItemRates(long customerId, Guid itemCodeId, Guid UOMForCustomerAndVendorId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid purchaseOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.ItemCodeId == itemCodeId);
                CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                if (itemCode == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"Item Code record not found.";
                    return response;
                }

                string UOMType = (from uomcv in db.UOMforCustomerAndVendor
                                  join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId
                                  where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.Id == UOMForCustomerAndVendorId
                                  select uomt.MeasureTypeName).FirstOrDefault();


                ItemClassRateViewModel itemRateViewModel;

                if (customerPriceSheet == null)
                {
                    #region If Customer Pricesheet Not Found Then Check Item Taxes and Will be added ON PO's Item's UnitPrice  
                    response.Data = itemRateViewModel = new ItemClassRateViewModel
                    {
                        Rate = 0,
                        IsTaxApply = false,
                        TaxAmount = 0,
                        UOMType = UOMType
                    };
                    return response;
                    #endregion

                }
                decimal taxPercentage = GetTaxPercentage(customerId, jobClassTypeId, leaseLocationId, branchLocationId);

                #region New Code For Dynamic Customer Pricesheet tab

                if (itemCode.IsCustomerRate)
                {
                    //ItemClassRateViewModel itemClassRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                    //                                                 join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id into bb
                    //                                                 from uomcv in bb.DefaultIfEmpty()
                    //                                                 where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                 join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into aa
                    //                                                 from uomt in aa.DefaultIfEmpty()
                    //                                                 where cpd.ApprovedStatus == (int)StatusEnum.Active
                    //                                                 && cpd.IsDeleted == false
                    //                                                 && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                    //                                                 && cpd.ItemCodeId == itemCode.ItemCodeId && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId
                    //                                                 select new ItemClassRateViewModel()
                    //                                                 {
                    //                                                     Rate = cpd.Price,
                    //                                                     IsTaxApply = cpd.Taxable == "Yes" ? true : false,
                    //                                                     TaxAmount = taxPercentage > 0 ? (cpd.Price * qty) * taxPercentage / 100 : 0,
                    //                                                     UOMType = uomt.MeasureTypeName
                    //                                                 }).FirstOrDefault();

                    //ItemClassRateViewModel itemClassRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                    //                                                 join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                    //                                                 where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                 where cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                 && cpd.IsDeleted == false
                    //                                                 && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                    //                                                 && cpd.ItemCodeId == itemCode.ItemCodeId && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId
                    //                                                 select new ItemClassRateViewModel()
                    //                                                 {
                    //                                                     Rate = cpd.Price,
                    //                                                     IsTaxApply = cpd.Taxable == "Yes" ? true : false,
                    //                                                     TaxAmount = taxPercentage > 0 ? (cpd.Price * qty) * taxPercentage / 100 : 0,
                    //                                                     UOMType = UOMType
                    //                                                 }).FirstOrDefault();
                    // Step 1: Get item name
                    var itemCodeName = itemCode.ItemCodeName.Trim().ToLower();

                    // Step 2: Try to get matching price by ItemCodeName and UOM
                    var itemClassRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                  join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                  join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                                                  where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        && cpd.IsDeleted == false
                                                        && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                        && ic.ItemCodeName.Trim().ToLower() == itemCodeName
                                                        && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId
                                                  select new ItemClassRateViewModel()
                                                  {
                                                      Rate = cpd.Price,
                                                      IsTaxApply = cpd.Taxable == "Yes",
                                                      TaxAmount = taxPercentage > 0 ? (cpd.Price * qty) * taxPercentage / 100 : 0,
                                                      UOMType = UOMType
                                                  }).FirstOrDefault();

                    // Optional: fallback match if UOM-based lookup fails
                    if (itemClassRateViewModel == null)
                    {
                        itemClassRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                  join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                  join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                                                  where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        && cpd.IsDeleted == false
                                                        && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                        && ic.ItemCodeName.Trim().ToLower() == itemCodeName
                                                  select new ItemClassRateViewModel()
                                                  {
                                                      Rate = cpd.Price,
                                                      IsTaxApply = cpd.Taxable == "Yes",
                                                      TaxAmount = taxPercentage > 0 ? (cpd.Price * qty) * taxPercentage / 100 : 0,
                                                      UOMType = UOMType
                                                  }).FirstOrDefault();
                    }

                    if (itemClassRateViewModel == null)
                    {
                        response.Data = itemRateViewModel = new ItemClassRateViewModel
                        {
                            Rate = 0,
                            IsTaxApply = false,
                            TaxAmount = 0,
                            UOMType = UOMType
                        };
                    }
                    else
                    {
                        response.Data = itemClassRateViewModel;
                        response.Message = "GetItemClassRates Success.";
                    }
                }
                else
                {
                    response.Data = itemRateViewModel = new ItemClassRateViewModel
                    {
                        Rate = 0,
                        IsTaxApply = false,
                        TaxAmount = 0,
                        UOMType = UOMType
                    };
                    response.Message = "GetItemClassRates Success.";
                }

                #endregion

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo GetItemClassRates - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomerPriceSheet GetItemClassRates failed.";
                return response;
            }
        }

        public ApiResponseModel GetItemRatesForEmployee(long customerId, long? subCustomerId, Guid employeeTitleId, Guid UOMForCustomerAndVendorId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, Guid UserId, bool IsProjectMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                // Get UOM type
                string UOMType = (from uomcv in db.UOMforCustomerAndVendor
                                  join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId
                                  where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.Id == UOMForCustomerAndVendorId
                                  select uomt.MeasureTypeName).FirstOrDefault();

                decimal taxPercentage = GetTaxPercentage(customerId, jobClassTypeId, leaseLocationId, branchLocationId);

                // Fallback to user payroll if ProjectMarkup is true
                if (IsProjectMarkup)
                {
                    var user = db.Employee.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ID == UserId);
                    var userPayroll = db.EmployeePayrollSetting.FirstOrDefault(p => p.EmployeeId == user.ID);
                    var UOMPayrollType = db.UOMforCustomerAndVendor.FirstOrDefault(p => p.Id == UOMForCustomerAndVendorId)?.UnitOfMeasureName;

                    decimal payrollRate = 0;
                    if (userPayroll != null && UOMPayrollType != null)
                    {
                        payrollRate = UOMPayrollType.ToLower().Contains("hourly")
                            ? userPayroll.HourlyPayRate ?? 0
                            : userPayroll.DayRatePayRate ?? 0;
                    }

                    response.Data = new ItemClassRateViewModel
                    {
                        Rate = payrollRate,
                        IsTaxApply = false,
                        TaxAmount = taxPercentage > 0 ? (payrollRate * qty) * taxPercentage / 100 : 0,
                        UOMType = UOMType
                    };
                    response.Message = "GetItemClassRates Success (Project Markup).";
                    return response;
                }

                // Get customer price sheet
                CustomerPriceSheet customerPriceSheet = new CustomerPriceSheet();
                if (subCustomerId > 0)
                {
                    customerPriceSheet = db.CustomerPriceSheet
                    .FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == subCustomerId);
                }
                else
                {
                    customerPriceSheet = db.CustomerPriceSheet
                    .FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                }


                if (customerPriceSheet == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "Customer Price Sheet not found.";
                    return response;
                }

                var employeeTitleName = db.EmployeeTitle
                    .Where(x => x.EmployeeTitleId == employeeTitleId)
                    .Select(x => x.EmployeeTitleName)
                    .FirstOrDefault();

                if (string.IsNullOrEmpty(employeeTitleName))
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "Employee Title not found.";
                    return response;
                }

                var match = (from cpd in db.CustomerPriceSheetDetail
                             join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                             join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                             where cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                   && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId
                                   && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                   && !cpd.IsDeleted
                                   && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                   && ic.ItemName == employeeTitleName
                                   && ic.ParentItemCodeId == null
                             select new ItemClassRateViewModel
                             {
                                 Rate = cpd.Price,
                                 IsTaxApply = cpd.Taxable == "Yes",
                                 TaxAmount = taxPercentage > 0 ? (cpd.Price * qty) * taxPercentage / 100 : 0,
                                 UOMType = UOMType
                             }).FirstOrDefault();

                if (match != null)
                {
                    response.Data = match;
                    response.Message = "GetItemClassRates Success.";
                    return response;
                }

                response.Code = (int)HttpStatusCode.NotFound;
                response.Message = "No matching rate found.";
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo GetItemRatesForEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetItemClassRates failed.";
                return response;
            }
        }
        public CustomerPriceSheetDetailViewModel AddCustomerPriceSheetDetail(long customerId)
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
                    CustomerId = customerId,
                    //ListOfItemCategory = (from ic in db.ItemCategory
                    //                      where ic.Status == (int)StatusEnum.Active
                    //                      orderby ic.ItemCategoryName ascending
                    //                      select new CategorySelectListItem()
                    //                      {
                    //                          CategoryName = ic.ItemCategoryName,
                    //                          Id = ic.ItemCategoryId,
                    //                          ParentId = ic.ParentCategoryId,
                    //                          ParentCategoryName = ic.ParentCategoryId != null ? db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == ic.ParentCategoryId).ItemCategoryName : string.Empty,
                    //                      }).ToList(),
                    ListOfTaxable = CommonMethods.YesNoDropDownList(),
                    ListOfApprovedStatus = approvedStatusList,
                    //ListOfItemClass = (from im in db.ItemClass
                    //                   where im.Status == (int)StatusEnum.Active
                    //                   select new SelectListItem()
                    //                   {
                    //                       Text = im.ItemClassName,
                    //                       Value = im.ItemClassId.ToString(),
                    //                   }).ToList(),
                    #region Old Code
                    //ListOfUOMForCustomerAndVendor = (from UOMCV in db.UOMforCustomerAndVendor
                    //                                 join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
                    //                                 where UOMCV.Status == (int)StatusEnum.Active
                    //                                 && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                 && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                    //                                 && UOMCV.CustomerId == customerId
                    //                                 orderby a.UnitOfMeasureName ascending
                    //                                 select new SelectListItem()
                    //                                 {
                    //                                     Text = a.UnitOfMeasureName,
                    //                                     Value = UOMCV.Id.ToString(),
                    //                                 }).ToList() 
                    #endregion

                    ListOfUOMForCustomerAndVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                         //join a in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals a.UnitOfMeasureId into aa
                                                         //from uom in aa.DefaultIfEmpty()
                                                     where uomcv.Status == (int)StatusEnum.Active
                                                         && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                         && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                         && (uomcv.CustomerId == customerId || uomcv.CustomerId == null)
                                                     orderby uomcv.CreatedDate
                                                     select new SelectListItem()
                                                     {
                                                         Text = uomcv.UnitOfMeasureName,
                                                         Value = uomcv.Id.ToString(),
                                                     }).ToList()
                };
                #region Old Code
                //if (customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor == null || customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor.Count == 0)
                //{
                //    #region Get ALL (Unit Of Measure)
                //    customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor = (from UOMCV in db.UOMforCustomerAndVendor
                //                                                                       join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
                //                                                                       where UOMCV.Status == (int)StatusEnum.Active
                //                                                                       && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                                                       && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                //                                                                       && UOMCV.CustomerId == null && UOMCV.VendorId == null
                //                                                                       orderby a.UnitOfMeasureName ascending
                //                                                                       select new SelectListItem()
                //                                                                       {
                //                                                                           Text = a.UnitOfMeasureName,
                //                                                                           Value = UOMCV.Id.ToString(),
                //                                                                       }).ToList();
                //    #endregion

                //} 
                #endregion
                return customerPriceSheetDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo AddCustomerPriceSheetDetail - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetCustomerPriceSheetDetail(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerPriceSheetDetailViewModel customerPriceSheetDetailViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                                                       join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                                                                       join ic in db.ItemCategory on cpd.ItemCategoryId equals ic.ItemCategoryId into aa
                                                                                       from ic in aa.DefaultIfEmpty()
                                                                                       where cpd.Id == id
                                                                                       select new CustomerPriceSheetDetailViewModel()
                                                                                       {
                                                                                           Id = cpd.Id,
                                                                                           CustomerId = cp.CustomerId,
                                                                                           ItemCategoryId = cpd.ItemCategoryId,
                                                                                           ItemClassId = cpd.ItemClassId,
                                                                                           ItemCodeId = cpd.ItemCodeId,
                                                                                           UOMForCustomerAndVendorId = cpd.UOMForCustomerAndVendorId,
                                                                                           Price = (cpd.NewPrice != null && cpd.NewPrice > 0) ? cpd.NewPrice.Value : cpd.Price,
                                                                                           Taxable = cpd.Taxable,
                                                                                           ApprovedStatus = cpd.ApprovedStatus,
                                                                                           ApprovedBy = cpd.ApprovedBy,
                                                                                           RejectReason = cpd.RejectReason ?? "",
                                                                                           IsEmployeeCategory = ic.ItemCategoryName.ToLower() == "Employee" ? true : false
                                                                                       }).FirstOrDefault();
                if (customerPriceSheetDetailViewModel != null)
                {
                    List<SelectListItem> approvedStatusList = new List<SelectListItem>
                    {
                        new SelectListItem{ Text=ApprovedStatusEnum.Approved.ToString(), Value = ((int)ApprovedStatusEnum.Approved).ToString() },
                        new SelectListItem{ Text=ApprovedStatusEnum.Pending.ToString() , Value = ((int)ApprovedStatusEnum.Pending).ToString() },
                    };
                    customerPriceSheetDetailViewModel.ListOfItemCategory = (from ic in db.ItemCategory
                                                                            where ic.Status == (int)StatusEnum.Active
                                                                            orderby ic.ItemCategoryName ascending
                                                                            select new CategorySelectListItem()
                                                                            {
                                                                                CategoryName = ic.ItemCategoryName,
                                                                                Id = ic.ItemCategoryId,
                                                                                ParentId = ic.ParentCategoryId,
                                                                                ParentCategoryName = ic.ParentCategoryId != null ? db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == ic.ParentCategoryId).ItemCategoryName : string.Empty,
                                                                            }).ToList();
                    customerPriceSheetDetailViewModel.ListOfItemClass = (from ic in db.ItemClass
                                                                         where ic.Status == (int)StatusEnum.Active
                                                                         orderby ic.ItemClassName ascending
                                                                         select new SelectListItem()
                                                                         {
                                                                             Text = ic.ItemClassName,
                                                                             Value = ic.ItemClassId.ToString(),
                                                                         }).ToList();
                    int page = 1;
                    int pageSize = 25;
                    var items = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type != (int)Intuit.Ipp.Data.ItemTypeEnum.Group : false));
                    var combinedList = items
                   .Select(dt => new ItemCodeSelectListData
                   {
                       id = dt.ItemCodeId.ToString(),
                       text = dt.ItemName,
                       category = dt.ItemCategoryId.ToString()
                   });

                    customerPriceSheetDetailViewModel.ListOfItem = combinedList
                                                       .OrderBy(dt => dt.text)
                                                       .Skip((page - 1) * pageSize)
                                                       .Take(pageSize)
                                                       .Select(dt => new ItemCodeSelectListData
                                                       {
                                                           id = dt.id.ToString(), // Convert GUID to string
                                                           text = dt.text
                                                       }).ToList();

                    if (customerPriceSheetDetailViewModel.ItemCodeId != Guid.Empty && !customerPriceSheetDetailViewModel.ListOfItem.Any(i => Guid.Parse(i.id) == customerPriceSheetDetailViewModel.ItemCodeId))
                    {
                        // If the selected item is not in the current results, add it at the top of the list
                        var selectedItem = combinedList
                            .Where(i => i.id == customerPriceSheetDetailViewModel.ItemCodeId.ToString())
                            .Select(i => new ItemCodeSelectListData { id = Convert.ToString(i.id), text = i.text })
                            .FirstOrDefault();

                        if (selectedItem != null)
                        {
                            // Add the selected item at the beginning of the list
                            customerPriceSheetDetailViewModel.ListOfItem.Insert(0, selectedItem);
                        }
                    }

                    ////customerPriceSheetDetailViewModel.ListOfItem = (from ic in db.ItemCode
                    ////                                                where ic.Status == (int)StatusEnum.Active
                    ////                                                && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    ////                                                && ic.ItemClassId == customerPriceSheetDetailViewModel.ItemClassId
                    ////                                                orderby ic.ItemDescription ascending
                    ////                                                select new SelectListItem()
                    ////                                                {
                    ////                                                    Text = ic.ItemDescription,
                    ////                                                    Value = ic.ItemCodeId.ToString(),
                    ////                                                }).ToList();
                    //customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor = (from UOMCV in db.UOMforCustomerAndVendor
                    //                                                                   join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
                    //                                                                   where UOMCV.Status == (int)StatusEnum.Active
                    //                                                                   && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                                   && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                    //                                                                   && UOMCV.CustomerId == customerPriceSheetDetailViewModel.CustomerId
                    //                                                                   orderby a.UnitOfMeasureName ascending
                    //                                                                   select new SelectListItem()
                    //                                                                   {
                    //                                                                       Text = a.UnitOfMeasureName,
                    //                                                                       Value = UOMCV.Id.ToString(),
                    //                                                                   }).ToList();
                    //if (customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor == null || customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor.Count == 0)
                    //{
                    //    #region Get ALL (Unit Of Measure)
                    //    customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor = (from UOMCV in db.UOMforCustomerAndVendor
                    //                                                                       join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
                    //                                                                       where UOMCV.Status == (int)StatusEnum.Active
                    //                                                                       && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                                       && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                    //                                                                       && UOMCV.CustomerId == null && UOMCV.VendorId == null
                    //                                                                       orderby a.UnitOfMeasureName ascending
                    //                                                                       select new SelectListItem()
                    //                                                                       {
                    //                                                                           Text = a.UnitOfMeasureName,
                    //                                                                           Value = UOMCV.Id.ToString(),
                    //                                                                       }).ToList();
                    //    #endregion

                    //}
                    if (customerPriceSheetDetailViewModel.IsEmployeeCategory)
                    {
                        customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                                                           where (uomcv.UnitOfMeasureName.ToLower() == "daily" || uomcv.UnitOfMeasureName.ToLower() == "hourly")
                                                                                           && uomcv.Status == (int)StatusEnum.Active
                                                                                           && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                           && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                                           && (uomcv.CustomerId == customerPriceSheetDetailViewModel.CustomerId || uomcv.CustomerId == null)
                                                                                           orderby uomcv.CreatedDate
                                                                                           select new SelectListItem()
                                                                                           {
                                                                                               Text = uomcv.UnitOfMeasureName,
                                                                                               Value = uomcv.Id.ToString(),
                                                                                           }).ToList();
                    }
                    else
                    {
                        customerPriceSheetDetailViewModel.ListOfUOMForCustomerAndVendor = (from uomcv in db.UOMforCustomerAndVendor
                                                                                               //join a in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals a.UnitOfMeasureId into aa
                                                                                               //from uom in aa.DefaultIfEmpty()
                                                                                           where uomcv.Status == (int)StatusEnum.Active
                                                                                               && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                               && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                                               && (uomcv.CustomerId == customerPriceSheetDetailViewModel.CustomerId || uomcv.CustomerId == null)
                                                                                           orderby uomcv.CreatedDate
                                                                                           select new SelectListItem()
                                                                                           {
                                                                                               Text = uomcv.UnitOfMeasureName,
                                                                                               Value = uomcv.Id.ToString(),
                                                                                           }).ToList();
                    }
                    customerPriceSheetDetailViewModel.ListOfTaxable = CommonMethods.YesNoDropDownList();
                    customerPriceSheetDetailViewModel.ListOfApprovedStatus = approvedStatusList;
                    response.Data = customerPriceSheetDetailViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo GetCustomerPriceSheetDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetCustomerPriceSheetDetail failed.";
                return response;
            }
        }

        public ApiResponseModel ChangeCustomerPriceSheetDetailApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    CustomerPriceSheetDetail po = db.CustomerPriceSheetDetail.FirstOrDefault(p => p.Id == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.CustomerRateApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.Price.ToString();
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
                ////CustomerPriceSheetDetail customerPriceSheetDetail = db.CustomerPriceSheetDetail.FirstOrDefault(p => p.Id == request.Id);
                ////if (customerPriceSheetDetail != null)
                ////{
                ////    customerPriceSheetDetail.ApprovedStatus = request.ApprovedStatus;
                ////    customerPriceSheetDetail.ApprovedBy = userRequiredInfo.FullName;
                ////    customerPriceSheetDetail.RejectReason = request.RejectReason;
                ////    db.Entry(customerPriceSheetDetail).State = EntityState.Modified;

                ////    db.SaveChanges();
                ////    response.Message = $"Customer PriceSheet Detail status changed  to {approvedStatusText} successfully.";
                ////}
                ////else
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////}
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the Customer PriceSheet Detail";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo ChangeCustomerPriceSheetDetailApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel DeleteCustomerPriceSheetDetail(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerPriceSheetDetail customerPriceSheetDetail = db.CustomerPriceSheetDetail.FirstOrDefault(p => p.Id == id);
                if (customerPriceSheetDetail != null)
                {
                    customerPriceSheetDetail.IsDeleted = true;
                    db.Entry(customerPriceSheetDetail).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Customer PriceSheet Detail {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo DeleteCustomerPriceSheetDetail - {ex}");
                response.Message = $"Customer PriceSheet Detail {CommonString.DeleteFailedMsg}";
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetAssetRates(long customerId, Guid assignAssetId, Guid UOMForCustomerAndVendorId, int qty, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                #region Default Value 0 Rate Loading.... 
                if (UOMForCustomerAndVendorId == Guid.Empty)
                {
                    ItemClassRateViewModel itemClassRateViewModel = new ItemClassRateViewModel
                    {
                        Rate = 0
                    };
                    response.Data = itemClassRateViewModel;
                    response.Message = "GetItemClassRates Success.";
                    return response;
                }
                #endregion

                AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(p => p.IsDeleted == false && p.Id == assignAssetId);
                if (assignAsset == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"Asset not found.";
                    return response;
                }
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.ItemCodeId == assignAsset.ItemCodeId);
                CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                if (itemCode == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"Item Code record not found.";
                    return response;
                }
                if (customerPriceSheet == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"No Customer PriceSheet record not found.";
                    return response;
                }

                decimal taxPercentage = GetTaxPercentage(customerId, jobClassTypeId, leaseLocationId, branchLocationId);

                #region New Code For Dynamic Customer Pricesheet tab

                if (itemCode.IsCustomerRate)
                {
                    ItemClassRateViewModel itemClassRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                                     join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                                     where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                     where cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                     && cpd.IsDeleted == false
                                                                     && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                                     && cpd.ItemCodeId == itemCode.ItemCodeId && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId
                                                                     select new ItemClassRateViewModel()
                                                                     {
                                                                         Rate = cpd.Price,
                                                                         IsTaxApply = cpd.Taxable == "Yes" ? true : false,
                                                                         TaxAmount = taxPercentage > 0 ? (cpd.Price * qty) * taxPercentage / 100 : 0
                                                                     }).FirstOrDefault();
                    if (itemClassRateViewModel == null)
                    {
                        #region Default Value 0 Rate Loading.... 

                        itemClassRateViewModel = new ItemClassRateViewModel
                        {
                            Rate = 0
                        };

                        #endregion

                        response.Data = itemClassRateViewModel;
                        response.Message = "GetItemClassRates Success.";
                    }
                    else
                    {
                        response.Data = itemClassRateViewModel;
                        response.Message = "GetItemClassRates Success.";
                    }
                }
                else
                {
                    #region Default Value 0 Rate Loading.... 

                    ItemClassRateViewModel itemClassRateViewModel = new ItemClassRateViewModel
                    {
                        Rate = 0
                    };

                    #endregion


                    response.Data = itemClassRateViewModel;
                    response.Message = "GetItemClassRates Success.";
                }

                #endregion

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo GetItemClassRates - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomerPriceSheet GetItemClassRates failed.";
                return response;
            }
        }

        public decimal GetTaxPercentage(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
        {
            try
            {
                string jobClassType = db.JobClassType.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.JobClassTypeId == jobClassTypeId)?.TaxApplicable;
                if (!string.IsNullOrEmpty(jobClassType) || jobClassType == "Yes")
                {
                    Customer customer = db.Customer.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.CustomerId == customerId);
                    if (customer != null)
                    {
                        if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
                        {
                            if (customer.CityId == null)
                            {
                                return 0;
                            }
                            else
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == customer.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    return jobTicketTaxMaster.TotalTaxPercentage;
                                }
                                else
                                {
                                    return 0;
                                }
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
                        {
                            LeaseLocation leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.LeaseLocationId == leaseLocationId);
                            if (leaseLocation != null && leaseLocation.CityId != null)
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == leaseLocation.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    return jobTicketTaxMaster.TotalTaxPercentage;
                                }
                                else
                                {
                                    return 0;
                                }
                            }
                            else
                            {
                                return 0;
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
                        {
                            BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.BranchId == branchLocationId);
                            if (branchLocation != null && branchLocation.CityId != null)
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == branchLocation.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    return jobTicketTaxMaster.TotalTaxPercentage;
                                }
                                else
                                {
                                    return 0;
                                }
                            }
                            else
                            {
                                return 0;
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                        {
                            CustomTaxRatesMaster customTaxRatesMaster = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.Id == customer.CustomTaxRatesId);
                            if (customTaxRatesMaster != null)
                            {
                                return customTaxRatesMaster.TaxPercentage;
                            }
                            else
                            {
                                return 0;
                            }
                        }
                    }
                    else
                    {
                        return 0;
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo GetTaxPercentage - {ex}");
                return 0;
            }
        }

        public ApiResponseModel FillUnitofMeasure(long customerId, bool isEmployeeCategory)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> unitOfMeasure = new List<SelectListItem>();
                if (isEmployeeCategory)
                {
                    unitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
                                     where (uomcv.UnitOfMeasureName.ToLower() == "daily" || uomcv.UnitOfMeasureName.ToLower() == "hourly")
                                     && uomcv.Status == (int)StatusEnum.Active
                                     && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                     && (uomcv.CustomerId == customerId || uomcv.CustomerId == null)
                                     orderby uomcv.CreatedDate
                                     select new SelectListItem()
                                     {
                                         Text = uomcv.UnitOfMeasureName,
                                         Value = uomcv.Id.ToString(),
                                     }).ToList();
                }
                else
                {
                    unitOfMeasure = (from uomcv in db.UOMforCustomerAndVendor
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
                }
                if (unitOfMeasure != null)
                {
                    response.Data = unitOfMeasure;
                    response.Message = "FillUnitofMeasure Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo FillUnitofMeasure - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillUnitofMeasure failed.";
            }
            return response;
        }

        public ApiResponseModel CPSItemCodeFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from cpd in db.CustomerPriceSheetDetail
                                    join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                    join itm in db.ItemCode on cpd.ItemCodeId equals itm.ItemCodeId
                                    where cpd.IsDeleted == false
                                    && cp.CustomerId == customerId
                                    select new SelectListItem()
                                    {
                                        Text = itm.ItemCodeName,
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
                    response.Message = " CPSItemCodeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo CPSItemCodeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CPSItemCodeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel CPSItemDescFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from cpd in db.CustomerPriceSheetDetail
                                    join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                    join itm in db.ItemCode on cpd.ItemCodeId equals itm.ItemCodeId
                                    where cpd.IsDeleted == false
                                    && cp.CustomerId == customerId
                                    select new SelectListItem()
                                    {
                                        Text = itm.ItemDescription,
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
                    response.Message = " CPSItemDescFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo CPSItemDescFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CPSItemDescFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel CPSItemCategoryFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from cpd in db.CustomerPriceSheetDetail
                                    join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                    join ic in db.ItemCategory on cpd.ItemCategoryId equals ic.ItemCategoryId into aa
                                    from ic in aa.DefaultIfEmpty()
                                    where cpd.IsDeleted == false
                                    && cp.CustomerId == customerId
                                    select new SelectListItem()
                                    {
                                        Text = ic.ItemCategoryName,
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
                    response.Message = " CPSItemCategoryFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo CPSItemCategoryFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CPSItemCategoryFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel CPSItemClassFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from cpd in db.CustomerPriceSheetDetail
                                    join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                    join cls in db.ItemClass on cpd.ItemClassId equals cls.ItemClassId
                                    where cpd.IsDeleted == false
                                    && cp.CustomerId == customerId
                                    select new SelectListItem()
                                    {
                                        Text = cls.ItemClassName,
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
                    response.Message = " CPSItemClassFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo CPSItemClassFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CPSItemClassFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel CPSUOMFilter(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from cpd in db.CustomerPriceSheetDetail
                                    join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                    join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                    where cpd.IsDeleted == false
                                    && cp.CustomerId == customerId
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
                    response.Message = " CPSUOMFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo CPSUOMFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CPSUOMFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ImportExcelSave(CustomerPriceSheetImportModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var dataSet = new DataSet();

                DataTable CustModelListdt = _CommonRepo.ToDataTable(request.customerPriceSheetList.Select(p => new
                {
                    p.ItemCodeId,
                    p.ItemCodeName,
                    p.ItemDescription,
                    p.ItemCategoryName,
                    p.ItemClassName,
                    p.UnitOfMeasureName,
                    p.Price,
                    p.Taxable
                }).ToList());

                // Increase the command timeout (e.g., 2 minutes = 120 seconds)
                short commandTimeout = 120; // Timeout in seconds

                List<CustomerPriceSheetDetailListViewModel> model = new List<CustomerPriceSheetDetailListViewModel>();
                db.LoadStoredProc("dbo.SP_ImportCustomerPriceSheet_New", true, commandTimeout)
                    .WithSqlParam("@CreatedBy", adminUserId)
                    .WithSqlParam("@CustomerId", request.customerId)
                    .WithSqlParam("@CustomerPriceSheetId", request.customerPriceSheetId)
                    .WithSqlParam("@CustPriceSheetListData", CustModelListdt)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<CustomerPriceSheetDetailListViewModel>().ToList();
                   });
                response.Data = model;
                response.Message = $"Customer Price Sheet {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo ImportExcelSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomerPriceSheetRepo Import Excel {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetItems(long customerId, string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                // Get the customer's name
                var customerName = db.Customer
                    .Where(c => c.CustomerId == customerId)
                    .Select(c => c.CustomerName)
                    .FirstOrDefault();

                // Find the customer's price sheet
                var customerPriceSheetId = db.CustomerPriceSheet
                    .Where(cps => cps.CustomerId == customerId && cps.Status == (int)StatusEnum.Active)
                    .Select(cps => cps.CustomerPriceSheetId)
                    .FirstOrDefault();

                if (customerPriceSheetId == Guid.Empty)
                {
                    response.Message = "No active price sheet found for customer";
                    response.Data = new ItemCodePaginationModel { results = new List<ItemCodeSelectListData>(), pagination = new { more = false } };
                    return response;
                }

                // Get items from customer price sheet that are not deleted and approved
                var query = from cpsd in db.CustomerPriceSheetDetail
                            join ic in db.ItemCode on cpsd.ItemCodeId equals ic.ItemCodeId
                            join uom in db.UOMforCustomerAndVendor on cpsd.UOMForCustomerAndVendorId equals uom.Id
                            where cpsd.CustomerPriceSheetId == customerPriceSheetId
                                  && cpsd.IsDeleted == false
                                  && cpsd.ApprovedStatus == (int)ApprovedStatusEnum.Approved  // Only approved items
                                  && ic.Status == (int)StatusEnum.Active
                                  && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                  && uom.Status == (int)StatusEnum.Active
                                  && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                            select new ItemCodeSelectListData
                            {
                                id = ic.ItemCodeId.ToString(),
                                text = ic.ItemName ?? ic.ItemCodeName,
                                ItemName = ic.ItemCodeName,
                                isbundle = false,
                                UOMId = uom.Id,
                                UOMName = uom.UnitOfMeasureName,
                                Price = cpsd.Price,
                                IsTaxable = cpsd.Taxable == "Yes"
                            };

                // Apply search filter
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    var lowerSearch = searchTerm.ToLower();
                    query = query.Where(dt =>
                        dt.ItemName.ToLower().Contains(lowerSearch) ||
                        dt.text.ToLower().Contains(lowerSearch));
                }

                var totalRecords = query.Count();
                var itemClasses = query
                                  .OrderBy(dt => dt.text)
                                  .Skip((page - 1) * pageSize)
                                  .Take(pageSize)
                                  .ToList();

                ItemCodePaginationModel itemCodePagination = new ItemCodePaginationModel
                {
                    results = itemClasses,
                    pagination = new { more = (page * pageSize) < totalRecords }
                };

                response.Data = itemCodePagination;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo GetItems - {ex}");
                response.Data = new ItemCodePaginationModel { results = new List<ItemCodeSelectListData>(), pagination = new { more = false } };
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItems failed: {ex.Message}";
            }
            return response;
        }
        public ApiResponseModel GetHistoryOfCustomerPriceSheet(Guid customerPriceSheetDetailId)
        {
            ApiResponseModel resonse = new ApiResponseModel();
            try
            {
                var customerPriceSheetDetailListViewModel = (from cpd in db.CustomerPriceSheetDetailHistory
                                                             join ic in db.ItemCategory on cpd.ItemCategoryId equals ic.ItemCategoryId into aa
                                                             from ic in aa.DefaultIfEmpty()
                                                             join cls in db.ItemClass on cpd.ItemClassId equals cls.ItemClassId into bb
                                                             from cls in bb.DefaultIfEmpty()
                                                             join itm in db.ItemCode on cpd.ItemCodeId equals itm.ItemCodeId
                                                             join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                             //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                             where cpd.CustomerPriceSheetDetailId == customerPriceSheetDetailId
                                                             orderby cpd.ApprovedStatus
                                                             select new CustomerPriceSheetDetailListViewModel()
                                                             {
                                                                 Id = cpd.Id,
                                                                 ItemCodeName = itm.ItemCodeName,
                                                                 ItemCodeId = cpd.ItemCodeId,
                                                                 ItemDescription = itm.ItemDescription,
                                                                 ItemCategoryName = ic.FullyQualifiedCategoryName,
                                                                 ItemClassName = cls.ItemClassName,
                                                                 UnitOfMeasureName = uomcv.UnitOfMeasureName,
                                                                 Price = cpd.Price.Value,
                                                                 ApprovedStatus = cpd.ApprovedStatus.Value,
                                                                 CreatedDate = cpd.CreatedDate,
                                                                 ApprovedBy = cpd.ApprovedBy
                                                             }).OrderByDescending(p => p.CreatedDate).ToList();
                resonse.Data = customerPriceSheetDetailListViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo GetCustomerPriceSheetDetails - {ex}");
            }
            return resonse;
        }

        public ApiResponseModel SeedEmployeeTitleItemCodeMappings()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var allTitles = db.EmployeeTitle
                    .Where(e => e.Status == (int)StatusEnum.Active && e.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    .ToList();

                var allItemCodes = db.ItemCode
                    .Where(i => i.Status == (int)StatusEnum.Active &&
                                i.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    .ToList();

                var newMappings = new List<EmployeeTitleItemCodeMap>();

                foreach (var title in allTitles)
                {
                    var matches = allItemCodes
    .Where(i =>
        (!string.IsNullOrEmpty(i.ItemDescription) &&
         i.ItemDescription.ToLower().Contains(title.EmployeeTitleName.Trim().ToLower()))
        ||
        (!string.IsNullOrEmpty(i.ItemFullName) &&
         i.ItemFullName.ToLower().Split(':').Any(part => part.Trim() == title.EmployeeTitleName.ToLower()))
    )
    .ToList();

                    foreach (var item in matches)
                    {
                        bool alreadyExists = db.EmployeeTitleItemCodeMap
                            .Any(m => m.EmployeeTitleId == title.EmployeeTitleId && m.ItemCodeId == item.ItemCodeId);

                        if (!alreadyExists)
                        {
                            newMappings.Add(new EmployeeTitleItemCodeMap
                            {
                                Id = Guid.NewGuid(),
                                EmployeeTitleId = title.EmployeeTitleId,
                                ItemCodeId = item.ItemCodeId,
                                IsActive = true,
                                CreatedDate = DateTime.UtcNow
                            });
                        }
                    }
                }

                if (newMappings.Any())
                {
                    db.EmployeeTitleItemCodeMap.AddRange(newMappings);
                    db.SaveChanges();
                    response.Message = $"Seeded {newMappings.Count} mappings.";
                    response.Data = newMappings.Count;
                }
                else
                {
                    response.Message = "No new mappings to seed.";
                    response.Data = 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerPriceSheetRepo SeedEmployeeTitleItemCodeMappings - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Error during seeding EmployeeTitleItemCodeMap.";
            }

            return response;
        }


    }
}
