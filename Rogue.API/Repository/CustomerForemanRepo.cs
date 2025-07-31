using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
using System.Threading.Tasks;

namespace Rogue.API.Repository
{
    public interface ICustomerForemanRepo
    {
        /// <summary>
        /// Get all customer foreman type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomerForeman(SearchRequestModel searchRequest);

        /// <summary>
        /// Get customer foreman by perticular customer foreman id from database.
        /// </summary>
        /// <param name="customerForemanId">The CustomerForeman identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomerForeman(string customerForemanId);

        /// <summary>
        /// Insert or update customer foreman in database.
        /// </summary>
        /// <param name="request"><see cref="CustomerForemanViewModel"/>The CustomerForeman model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveCustomerForeman(CustomerForemanViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete customer foreman by perticular customer foreman id from database.
        /// </summary>
        /// <param name="customerForemanId">The CustomerForeman identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteCustomerForeman(string customerForemanId);
        ApiResponseModel AllDelete(List<Guid> ids);

        /// <summary>
        /// Check customer foreman duplicate exist or not in database
        /// </summary>
        /// <param name="firstName">The customer foreman first name identifier.</param>
        /// <param name="lastName">The customer last name identifier.</param>
        /// <param name="customerForemanId">The customer foreman identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateCustomerForeman(string firstName, string lastName, Guid customerForemanId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="CustomerForemanViewModel"/> object.
        /// </returns>
        CustomerForemanViewModel Add();

        /// <summary>
        /// Get customer foreman list base on customer
        /// </summary>
        /// <param name="CustomerId">The Customer identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel GetCustomerRepresentativeList(long CustomerId);

        /// <summary>
        /// Get customer foreman list base on multiple customer
        /// </summary>
        /// <param name="customerIds">The Customer identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetMultipleCustomersRepresentativeList(string customerIds);

        /// <summary>
        /// This is use for grid column customers dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CustomerFilter();

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
        Task<ApiResponseModel> ImportExcelSave(List<CustomerForemanExcelViewModel> request, Guid adminUserId);
        ApiResponseModel FillCustBranch(long custId);
        ApiResponseModel GetSubCustomersByParentId(long parentCustomerId);
    }

    public class CustomerForemanRepo : ICustomerForemanRepo
    {
        private readonly ILogger<CustomerForemanRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public CustomerForemanRepo(ILogger<CustomerForemanRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllCustomerForeman(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                CustomerForemanViewModelData customerForemanViewModelData = new CustomerForemanViewModelData();
                IQueryable<CustomerForemanViewModel> customerForemanViewModels = (from cf in db.CustomerForeman
                                                                                  join c in db.Customer on cf.CustomerId equals c.CustomerId into cc
                                                                                  from cust in cc.DefaultIfEmpty()
                                                                                  join sm in db.StateMaster on cf.StateId equals sm.StateId into smm
                                                                                  from smt in smm.DefaultIfEmpty()
                                                                                  join cm in db.CountyMaster on cf.StateId equals cm.CountyId into cmm
                                                                                  from cmt in cmm.DefaultIfEmpty()
                                                                                  join ct in db.CityMaster on cf.CityId equals ct.CityId into ctm
                                                                                  from ctmt in ctm.DefaultIfEmpty()
                                                                                  where cf.Status != (int)StatusEnum.Deleted
                                                                                  orderby cf.CreatedDate descending
                                                                                  select new CustomerForemanViewModel()
                                                                                  {
                                                                                      CustomerForemanId = cf.CustomerForemanId,
                                                                                      FirstName = cf.FirstName,
                                                                                      LastName = cf.LastName,
                                                                                      FullName = cf.FirstName + ' ' + cf.LastName,
                                                                                      CustomerId = cf.CustomerId,
                                                                                      CustomerName = cust.CustomerName,
                                                                                      Phone = cf.Phone,
                                                                                      Email = cf.Email.ToLower(),
                                                                                      Description = cf.Description,
                                                                                      Address = cf.Address,
                                                                                      StateId = cf.StateId,
                                                                                      CountyId = cf.CountyId,
                                                                                      CityId = cf.CityId,
                                                                                      ZipCode = cf.ZipCode,
                                                                                      CreatedBy = cf.CreatedBy,
                                                                                      CreatedDate = cf.CreatedDate,
                                                                                      UpdatedBy = cf.UpdatedBy,
                                                                                      UpdatedDate = cf.UpdatedDate,
                                                                                      Status = cf.Status,
                                                                                      ApprovedStatus = cf.ApprovedStatus,
                                                                                      ApprovedBy = cf.ApprovedBy,
                                                                                      RejectReason = cf.RejectReason ?? "",
                                                                                      State = smt != null ? smt.StateName : "",
                                                                                      County = cmt != null ? cmt.CountyName : "",
                                                                                      City = ctmt != null ? ctmt.CityName : "",
                                                                                      BranchesName = string.Join("@,@ ", (from b in db.BranchLocation
                                                                                                                          join blm in db.CustomerForemanBranchMapping on b.BranchId equals blm.BranchId
                                                                                                                          where blm.CustForId == cf.CustomerForemanId
                                                                                                                          select b.BranchLocationName)),
                                                                                  }).OrderBy(s => s.CustomerName);

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    customerForemanViewModels = customerForemanViewModels.Where(e => (e.CustomerName != null && e.CustomerName.ToLower().Contains(searchTextLower)) ||
                     (e.FullName).ToLower().Contains(searchTextLower));
                }

                customerForemanViewModels = customerForemanViewModels.ApplyFiltering(searchRequest.request.Filters);
                customerForemanViewModelData.Total = customerForemanViewModels.Count();
                customerForemanViewModels = customerForemanViewModels.ApplySorting(searchRequest.request.Sorts);
                customerForemanViewModels = customerForemanViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);

                customerForemanViewModelData.Data = customerForemanViewModels.ToList();

                response.Data = customerForemanViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo GetAllCustomerForeman - {ex}");

                return null;
            }
        }

        public ApiResponseModel GetCustomerForeman(string customerForemanId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerForemanViewModel customerForemanViewModel = (from cf in db.CustomerForeman
                                                                     join c in db.Customer on cf.CustomerId equals c.CustomerId into cc
                                                                     from cust in cc.DefaultIfEmpty()
                                                                     where cf.Status != (int)StatusEnum.Deleted
                                                                     && cf.CustomerForemanId.ToString() == customerForemanId
                                                                     select new CustomerForemanViewModel()
                                                                     {
                                                                         CustomerForemanId = cf.CustomerForemanId,
                                                                         FirstName = cf.FirstName,
                                                                         LastName = cf.LastName,
                                                                         CustomerId = cf.CustomerId,
                                                                         SubCustomerId = cf.SubCustomerId,
                                                                         CustomerName = cust.CustomerName,
                                                                         Phone = cf.Phone,
                                                                         Email = cf.Email.ToLower(),
                                                                         FaxNumber = cf.FaxNumber,
                                                                         Description = cf.Description,
                                                                         Address = cf.Address,
                                                                         StateId = cf.StateId,
                                                                         CountyId = cf.CountyId,
                                                                         CityId = cf.CityId,
                                                                         ZipCode = cf.ZipCode,
                                                                         CreatedBy = cf.CreatedBy,
                                                                         CreatedDate = cf.CreatedDate,
                                                                         UpdatedBy = cf.UpdatedBy,
                                                                         UpdatedDate = cf.UpdatedDate,
                                                                         Status = cf.Status,
                                                                         ApprovedStatus = cf.ApprovedStatus,
                                                                         ApprovedBy = cf.ApprovedBy,
                                                                         RejectReason = cf.RejectReason ?? ""
                                                                     }).FirstOrDefault();
                if (customerForemanViewModel != null)
                {
                    customerForemanViewModel.BranchsIds = (from am in db.CustomerForemanBranchMapping
                                                           where am.CustForId == customerForemanViewModel.CustomerForemanId
                                                           select am.BranchId).ToList();
                    //customerForemanViewModel.ListOfBranchs = (from lm in db.BranchLocationCustomerMapping
                    //                                          join b in db.BranchLocation on lm.BranchId equals b.BranchId
                    //                                          where lm.CustomerId == customerForemanViewModel.CustomerId && b.Status == (int)StatusEnum.Active

                    //                                          select new SelectListItem()
                    //                                       {
                    //                                           Text = b.BranchLocationName,
                    //                                           Value = lm.BranchId.ToString(),
                    //                                       }).ToList();
                    customerForemanViewModel.ListOfBranchs = db.BranchLocation
                     .Where(bl => bl.Status == (int)StatusEnum.Active
                                  && (bl.BranchLocationName.ToLower() == "midland, tx"
                                      || bl.BranchLocationName.ToLower() == "haltom city, tx"))
                     .OrderBy(bl => bl.BranchLocationName)
                     .Select(bl => new SelectListItem
                     {
                         Text = bl.BranchLocationName,
                         Value = bl.BranchId.ToString()
                     })
                     .ToList();
                    foreach (long selectedValue in customerForemanViewModel.BranchsIds)
                    {
                        foreach (SelectListItem item in customerForemanViewModel.ListOfBranchs)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }
                    customerForemanViewModel.ListOfState = (from lm in db.StateMaster
                                                            orderby lm.StateName
                                                            select new SelectListItem
                                                            {
                                                                Text = lm.StateName,
                                                                Value = lm.StateId.ToString(),
                                                            }).ToList();
                    customerForemanViewModel.ListOfCounty = (from cm in db.CountyMaster
                                                             orderby cm.CountyName
                                                             where cm.StateId == customerForemanViewModel.StateId
                                                             select new SelectListItem
                                                             {
                                                                 Text = cm.CountyName,
                                                                 Value = cm.CountyId.ToString(),
                                                             }).ToList();
                    customerForemanViewModel.ListOfCity = (from ctm in db.CityMaster
                                                           orderby ctm.CityName
                                                           where ctm.CountyId == customerForemanViewModel.CountyId
                                                           select new SelectListItem
                                                           {
                                                               Text = ctm.CityName,
                                                               Value = ctm.CityId.ToString(),
                                                           }).ToList();

                    customerForemanViewModel.ListOfCustomer = (from r in db.Customer
                                                               where r.Status == (int)StatusEnum.Active
                                                               orderby r.CustomerName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = r.CustomerName,
                                                                   Value = r.CustomerId.ToString(),
                                                               }).ToList();

                    customerForemanViewModel.ListOfSubCustomers = db.Customer
                    .Where(x => x.ParentCustomerId == customerForemanViewModel.CustomerId && x.Status == (int)StatusEnum.Active)
                    .OrderBy(x => x.CustomerName)
                    .Select(x => new SelectListItem
                    {
                        Text = x.CustomerName,
                        Value = x.CustomerId.ToString(),
                        Selected = x.CustomerId == customerForemanViewModel.SubCustomerId
                    }).ToList();
                    response.Data = customerForemanViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo GetCustomerForeman - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveCustomerForeman(CustomerForemanViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerForeman customerForeman;
                if (request.CustomerForemanId != Guid.Empty)//Update
                {
                    customerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == request.CustomerForemanId);
                    customerForeman.UpdatedBy = request.UpdatedBy;
                    customerForeman.UpdatedDate = request.UpdatedDate;
                    db.Entry(customerForeman).State = EntityState.Modified;

                    #region Delete & Insert  BranchMapping

                    List<CustomerForemanBranchMapping> oldBranchMappingList = db.CustomerForemanBranchMapping.Where(p => p.CustForId == customerForeman.CustomerForemanId).ToList();
                    if (oldBranchMappingList != null && oldBranchMappingList.Count > 0)
                    {
                        db.CustomerForemanBranchMapping.RemoveRange(oldBranchMappingList);
                    }
                    if (request.BranchsIds != null)
                    {
                        List<CustomerForemanBranchMapping> custrepBranchMappings = request.BranchsIds.Select(p => new CustomerForemanBranchMapping
                        {
                            CustForId = customerForeman.CustomerForemanId,
                            BranchId = p,
                        }).ToList();
                        if (custrepBranchMappings != null && custrepBranchMappings.Count > 0)
                        {
                            db.CustomerForemanBranchMapping.AddRange(custrepBranchMappings);
                        }
                    }
                    #endregion
                }
                else //Insert
                {
                    customerForeman = new CustomerForeman
                    {
                        CustomerForemanId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.CustomerForeman.Add(customerForeman);
                }
                customerForeman.FirstName = request.FirstName;
                customerForeman.LastName = request.LastName;
                customerForeman.CustomerId = request.CustomerId;
                customerForeman.SubCustomerId = request.SubCustomerId;
                customerForeman.Phone = request.Phone;
                customerForeman.Email = request.Email.ToLower();
                customerForeman.Address = request.Address;
                customerForeman.Description = request.Description;
                customerForeman.CityId = request.CityId;
                customerForeman.StateId = request.StateId;
                customerForeman.CountyId = request.CountyId;
                customerForeman.ZipCode = request.ZipCode;
                customerForeman.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                db.SaveChanges();

                if (request.CustomerForemanId == Guid.Empty)
                {
                    #region Insert In  BranchLocationCustomerMapping
                    if (request.BranchsIds != null)
                    {
                        List<CustomerForemanBranchMapping> custrepBranchMappings = request.BranchsIds.Select(p => new CustomerForemanBranchMapping
                        {
                            CustForId = customerForeman.CustomerForemanId,
                            BranchId = p,
                        }).ToList();
                        if (custrepBranchMappings != null && custrepBranchMappings.Count > 0)
                        {
                            db.CustomerForemanBranchMapping.AddRange(custrepBranchMappings);
                        }
                        db.SaveChanges();
                    }
                    #endregion

                }

                response.Message = $"Customer Foreman {CommonString.SaveMsg}";
                response.Data = customerForeman.CustomerForemanId;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.JobCommissionerApproval, customerForeman.CustomerForemanId.ToString(), request.CustomerForemanId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.CustomerForemanId == Guid.Empty ? false : true);

            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo SaveCustomerForeman - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Data = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel DeleteCustomerForeman(string customerForemanId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.PurchaseOrder.Count(p => p.CustomerForemanId.ToString() == customerForemanId);
                if (usedCount > 0)
                    message = "Purchase Order";
                else if (usedCount <= 0)
                {
                    usedCount = db.JobTicket.Count(p => p.CustomerForemanId.ToString() == customerForemanId);
                    message = "Job Ticket";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.Project.Count(p => p.CustomerForemanId.ToString() == customerForemanId);
                    message = "Project";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.LeaseStartAsset.Count(p => p.CustomerRepresentativeId.ToString() == customerForemanId);
                    message = "Lease Start Asset";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.LeaseTransferAsset.Count(p => p.CustomerRepresentativeId.ToString() == customerForemanId);
                    message = "Lease Transfer Asset";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.ReserveAsset.Count(p => p.CustomerRepresentativeId.ToString() == customerForemanId);
                    message = "Reserve Asset";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Customer Representative because it is already used in {message}.";
                    return response;
                }

                #region Delete   BranchLocationCustomerMapping

                List<CustomerForemanBranchMapping> oldcustrepBranchMappingList = db.CustomerForemanBranchMapping.Where(p => p.CustForId.ToString() == customerForemanId).ToList();
                if (oldcustrepBranchMappingList != null && oldcustrepBranchMappingList.Count > 0)
                {
                    db.CustomerForemanBranchMapping.RemoveRange(oldcustrepBranchMappingList);
                }
                #endregion

                CustomerForeman customerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId.ToString() == customerForemanId);
                if (customerForeman != null)
                {
                    customerForeman.Status = (int)StatusEnum.Deleted;
                    db.Entry(customerForeman).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Customer Foreman {CommonString.DeleteMsg}";
                    response.Data = customerForeman.CustomerForemanId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo DeleteCustomerForeman - {ex}");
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
                    string customerForemanId = item.ToString();

                    int usedCount = 0;
                    string message = "";
                    usedCount = db.PurchaseOrder.Count(p => p.CustomerForemanId.ToString() == customerForemanId);
                    if (usedCount > 0)
                        message = "Purchase Order";
                    else if (usedCount <= 0)
                    {
                        usedCount = db.JobTicket.Count(p => p.CustomerForemanId.ToString() == customerForemanId);
                        message = "Job Ticket";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.Project.Count(p => p.CustomerForemanId.ToString() == customerForemanId);
                        message = "Project";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.LeaseStartAsset.Count(p => p.CustomerRepresentativeId.ToString() == customerForemanId);
                        message = "Lease Start Asset";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.LeaseTransferAsset.Count(p => p.CustomerRepresentativeId.ToString() == customerForemanId);
                        message = "Lease Transfer Asset";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.ReserveAsset.Count(p => p.CustomerRepresentativeId.ToString() == customerForemanId);
                        message = "Reserve Asset";
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete Customer Representative because it is already used in {message}.";
                        return response;
                    }

                    #region Delete   BranchLocationCustomerMapping

                    List<CustomerForemanBranchMapping> oldcustrepBranchMappingList = db.CustomerForemanBranchMapping.Where(p => p.CustForId.ToString() == customerForemanId).ToList();
                    if (oldcustrepBranchMappingList != null && oldcustrepBranchMappingList.Count > 0)
                    {
                        db.CustomerForemanBranchMapping.RemoveRange(oldcustrepBranchMappingList);
                    }
                    #endregion

                    CustomerForeman customerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId.ToString() == customerForemanId);
                    if (customerForeman != null)
                    {
                        customerForeman.Status = (int)StatusEnum.Deleted;
                        db.Entry(customerForeman).State = EntityState.Modified;
                        db.SaveChanges();

                        response.Data = customerForeman.CustomerForemanId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"Customer Foreman {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo DeleteCustomerForeman - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateCustomerForeman(string firstName, string lastName, Guid customerForemanId)
        {
            try
            {
                bool Isdup = false;
                if (customerForemanId != Guid.Empty)
                    Isdup = db.CustomerForeman.Any(p => p.FirstName == firstName && p.LastName == lastName && p.CustomerForemanId != customerForemanId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.CustomerForeman.Any(p => p.FirstName == firstName && p.LastName == lastName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo IsDuplicateCustomerForeman - {ex}");
                return false;
            }
        }

        public CustomerForemanViewModel Add()
        {
            try
            {
                CustomerForemanViewModel customerForemanViewModel = new CustomerForemanViewModel
                {
                    ListOfState = (from r in db.StateMaster
                                   where r.Status == (int)StatusEnum.Active
                                   orderby r.StateName ascending
                                   select new SelectListItem()
                                   {
                                       Text = r.StateName,
                                       Value = r.StateId.ToString(),
                                   }).ToList(),
                    ListOfBranchs = (from blm in db.BranchLocationCustomerMapping
                                    join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                    where bl.Status == (int)StatusEnum.Active
                                    orderby bl.BranchLocationName
                                    select new SelectListItem
                                    {
                                        Text = bl.BranchLocationName,
                                        Value = bl.BranchId.ToString()
                                    }).Distinct().ToList()
                };
                return customerForemanViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetCustomerRepresentativeList(long CustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> CustomerList = new List<SelectListItem>();
                CustomerList = (from r in db.CustomerForeman
                                where r.Status == (int)StatusEnum.Active
                                && r.CustomerId == CustomerId
                                orderby (Convert.ToString(r.FirstName) + " " + Convert.ToString(r.LastName)).Trim() ascending
                                select new SelectListItem()
                                {
                                    Text = (Convert.ToString(r.FirstName) + " " + Convert.ToString(r.LastName)).Trim(),
                                    Value = r.CustomerForemanId.ToString(),
                                }).ToList();

                if (CustomerList == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Message = "Success.";
                    response.Data = CustomerList;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo GetCustomerRepresentativeList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Get Customer Representative List failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel GetMultipleCustomersRepresentativeList(string customerIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> customerRepList = new List<SelectListItem>();
                //customerIds - 1 means all Customer
                if (customerIds == "-1")
                {
                    customerRepList = (from r in db.CustomerForeman
                                       where r.Status == (int)StatusEnum.Active
                                       orderby (r.FirstName + " " + r.LastName) ascending
                                       select new SelectListItem()
                                       {
                                           Text = r.FirstName + " " + r.LastName,
                                           Value = r.CustomerForemanId.ToString(),
                                       }).ToList();
                }
                else
                {
                    List<string> customerIdsList = customerIds.Split(',').Select(p => p).ToList();
                    customerRepList = (from r in db.CustomerForeman
                                       where r.Status == (int)StatusEnum.Active
                                       && customerIdsList.Contains(r.CustomerId.ToString())
                                       orderby (r.FirstName + " " + r.LastName) ascending
                                       select new SelectListItem()
                                       {
                                           Text = r.FirstName + " " + r.LastName,
                                           Value = r.CustomerForemanId.ToString(),
                                       }).ToList();
                }
                if (customerRepList == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Message = "Success.";
                    response.Data = customerRepList;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo GetMultipleCustomersRepresentativeList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel CustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from cf in db.CustomerForeman
                                    join c in db.Customer on cf.CustomerId equals c.CustomerId into cc
                                    from cust in cc.DefaultIfEmpty()
                                    where cf.Status != (int)StatusEnum.Deleted
                                    orderby cf.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = cust.CustomerName,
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
                    response.Message = "CustomerFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo CustomerFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomerFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.CustomerForeman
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
                _logger.LogError($"CustomerForemanRepo GetApproveBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ApproveBy failed.";
                response.Data = new List<SelectListItem>();
                return response;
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

                    CustomerForeman po = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.JobCommissionerApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.FirstName + " " + po.LastName;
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
                _logger.LogError($"CustomerForemanRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public async Task<ApiResponseModel> ImportExcelSave(List<CustomerForemanExcelViewModel> request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var dataSet = new DataSet();
                DataTable dt = JsonConvert.DeserializeObject<DataTable>(JsonConvert.SerializeObject(request));

                short commandTimeout = 120; // Timeout in seconds

                List<CustomerForemanExcelViewModel> model = new List<CustomerForemanExcelViewModel>();
                dt.Columns.Remove("RejectReason");
                db.LoadStoredProc("dbo.SP_ImportCustomerRepresentative", true, commandTimeout)
                    .WithSqlParam("@CreatedBy", adminUserId)
                    .WithSqlParam("@CustomerRepresentativeTableType", dt)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<CustomerForemanExcelViewModel>().ToList();
                   });

                response.Data = model;
                response.Message = $"Customer {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo ImportExcelSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomerForemanRepo Import Excel {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel FillCustBranch(long custId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfCustBranch = new List<SelectListItem>();
                //listOfCustBranch = (from lm in db.BranchLocationCustomerMapping
                //                    join b in db.BranchLocation on lm.BranchId equals b.BranchId
                //                    where lm.CustomerId == custId && b.Status ==(int)StatusEnum.Active
                //                    orderby b.BranchLocationName ascending
                //                    select new SelectListItem
                //                    {
                //                        Text = b.BranchLocationName,
                //                        Value = lm.BranchId.ToString(),
                //                    }).ToList();

                listOfCustBranch = db.BranchLocation
                     .Where(bl => bl.Status == (int)StatusEnum.Active
                                  && (bl.BranchLocationName.ToLower() == "midland, tx"
                                      || bl.BranchLocationName.ToLower() == "haltom city, tx"))
                     .OrderBy(bl => bl.BranchLocationName)
                     .Select(bl => new SelectListItem
                     {
                         Text = bl.BranchLocationName,
                         Value = bl.BranchId.ToString()
                     })
                     .ToList();
                if (listOfCustBranch == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfCustBranch;
                    response.Message = "FillCustBranch Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo FillCustBranch - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillCustBranch failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel GetSubCustomersByParentId(long parentCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var subCustomers = (from c in db.Customer
                                    where c.ParentCustomerId == parentCustomerId && c.Status == (int)StatusEnum.Active
                                    orderby c.CustomerName
                                    select new SelectListItem
                                    {
                                        Text = c.CustomerName,
                                        Value = c.CustomerId.ToString()
                                    }).ToList();

                if (subCustomers == null || !subCustomers.Any())
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "No sub-customers found.";
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Code = (int)HttpStatusCode.OK;
                    response.Message = "Sub-customers fetched successfully.";
                    response.Data = subCustomers;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo GetSubCustomersByParentId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "An error occurred while fetching sub-customers.";
                response.Data = new List<SelectListItem>();
            }

            return response;
        }
    }
}
