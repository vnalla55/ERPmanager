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
using System.Threading.Tasks;
using static Rogue.API.Controllers.BranchLocationController;

namespace Rogue.API.Repository
{
    public interface IBranchLocationRepo
    {
        /// <summary>
        /// Get all branch location from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllBranchLocation(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all branch user from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBranchUsers(SearchRequestModel searchRequest);

        /// <summary>
        /// Get branch location  by perticular branch location id from database.
        /// </summary>
        /// <param name="branchId">The BidItem identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBranchLocation(long branchId);

        /// <summary>
        /// Insert or update branch location  in database.
        /// </summary>
        /// <param name="request"><see cref="BranchLocationViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> SaveBranchLocation(BranchLocationViewModel request);

        /// <summary>
        /// Delete branch location  by perticular base branch location  id from database.
        /// </summary>
        /// <param name="branchId">The BranchLocation identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> DeleteBranchLocation(long branchId);

        /// <summary>
        /// Check branch location  duplicate exist or not in database
        /// </summary>
        /// <param name="branchLocationName">The branch location name identifier.</param>
        /// <param name="branchId">The branch location identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateBranchLocation(string branchLocationName, long branchId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="BranchLocationViewModel"/> object.
        /// </returns>
        BranchLocationViewModel Add();

        /// <summary>
        /// This is use for grid column branch location name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BranchLocationBrnachNameFilter();

        /// <summary>
        /// This is use for grid column city dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BranchLocationCityFilter();

        /// <summary>
        /// This is use for grid column user name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BranchUserNameFilter(long branchLocationId);

        /// <summary>
        /// This is use for grid column department name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BranchUserDepartmentNameFilter(long branchLocationId);

        /// <summary>
        /// This is use for grid column user branch name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BranchUserBranchNameFilter(long branchLocationId);
        ApiResponseModel AssignEmployeesToBranch(AssignBranchUsersRequest request);
    }

    public class BranchLocationRepo : IBranchLocationRepo
    {
        private readonly ILogger<BranchLocationRepo> _logger;
        public RogueDbContext db;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly IBillDotComRepository _BillDotComRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public BranchLocationRepo(ILogger<BranchLocationRepo> logger, RogueDbContext _db, IQuickbookRepository quickbookRepository, IBillDotComRepository billDotComRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _quickbookRepository = quickbookRepository;
            _BillDotComRepository = billDotComRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllBranchLocation(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                BranchLocationViewModelData branchLocationViewModelData = new BranchLocationViewModelData();
                var allEmployees = db.Employee
                    .Where(e => e.Status != (int)StatusEnum.Deleted)
                    .ToList(); // Needed for NoOfUsers

                var branchLocationData = (from b in db.BranchLocation
                                          join a in db.StateMaster on b.StateId equals a.StateId into aa
                                          from sm in aa.DefaultIfEmpty()
                                          join d in db.CountyMaster on b.CountyId equals d.CountyId into dd
                                          from counm in dd.DefaultIfEmpty()
                                          join c in db.CityMaster on b.CityId equals c.CityId into cc
                                          from cm in cc.DefaultIfEmpty()
                                          where b.Status != (int)StatusEnum.Deleted
                                          orderby b.BranchLocationName
                                          select new
                                          {
                                              b,
                                              StateName = sm.StateName,
                                              CityName = cm.CityName,
                                              CountyName = counm.CountyName
                                          }).AsEnumerable();

                var branchLocationViewModels = branchLocationData.Select(x => new BranchLocationViewModel
                {
                    BranchId = x.b.BranchId,
                    BranchProfileName = x.b.BranchLocationName,
                    Address = x.b.Address,
                    State = x.StateName,
                    City = x.CityName,
                    County = x.CountyName,
                    ZipCode = x.b.ZipCode,
                    Note = x.b.Note,
                    CreatedBy = x.b.CreatedBy,
                    CreatedDate = x.b.CreatedDate,
                    UpdatedBy = x.b.UpdatedBy,
                    UpdatedDate = x.b.UpdatedDate,
                    Status = x.b.Status,
                    NoOfUsers = allEmployees.Count(emp =>
                        emp.BranchLocationIds?.Split(',').Contains(x.b.BranchId.ToString()) == true),

                    CustomerName = string.Join("@,@ ", db.Customer
                        .Join(db.BranchLocationCustomerMapping,
                              c => c.CustomerId,
                              m => m.CustomerId,
                              (c, m) => new { c.CustomerName, c.Status, m.BranchId })
                        .Where(x2 => x2.BranchId == x.b.BranchId && x2.Status == (int)StatusEnum.Active)
                        .Select(x2 => x2.CustomerName)
                        .ToList()),

                    BillingTypeName = string.Join("@,@ ", db.FieldTicketBilingType
                        .Join(db.BilingTypeBranchMapping,
                              b => b.BilingTypeId,
                              m => m.BilingTypeId,
                              (b, m) => new { b.BilingTypeName, b.Status, m.BranchId })
                        .Where(x2 => x2.BranchId == x.b.BranchId && x2.Status == (int)StatusEnum.Active)
                        .Select(x2 => x2.BilingTypeName)
                        .ToList()),

                    JobTypeName = string.Join("@,@ ", db.JobClassType
                        .Join(db.JobClassTypeBranchMapping,
                              j => j.JobClassTypeId,
                              m => m.JobClassTypeId,
                              (j, m) => new { j.JobClassTypeName, j.Status, m.BranchId })
                        .Where(x2 => x2.BranchId == x.b.BranchId && x2.Status == (int)StatusEnum.Active)
                        .Select(x2 => x2.JobClassTypeName)
                        .ToList()),

                    ItemClassName = string.Join("@,@ ", db.ItemClass
                        .Join(db.ItemClassBranchMapping,
                              i => i.ItemClassId,
                              m => m.ItemClassId,
                              (i, m) => new { i.ItemClassName, i.Status, m.BranchId })
                        .Where(x2 => x2.BranchId == x.b.BranchId && x2.Status == (int)StatusEnum.Active)
                        .Select(x2 => x2.ItemClassName)
                        .ToList()),
                }).AsQueryable();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    branchLocationViewModels = branchLocationViewModels.Where(e => e.BranchProfileName.ToLower().Contains(searchTextLower) || (e.Address != null && e.Address.ToLower().Contains(searchTextLower)) ||
                                              (e.City != null && e.City.ToLower().Contains(searchTextLower)) || (e.State != null && e.State.ToLower().Contains(searchTextLower)) ||
                                              (e.ZipCode != null && e.ZipCode.ToLower().Contains(searchTextLower)) ||
                                               e.NoOfUsers.ToString().Contains(searchRequest.searchText));
                }
                branchLocationViewModels = branchLocationViewModels.ApplyFiltering(searchRequest.request.Filters);
                branchLocationViewModelData.Total = branchLocationViewModels.Count();
                branchLocationViewModels = branchLocationViewModels.ApplySorting(searchRequest.request.Sorts);
                branchLocationViewModels = branchLocationViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                branchLocationViewModelData.Data = branchLocationViewModels.ToList();
                response.Data = branchLocationViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo GetAllBranchLocation - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetBranchUsers(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                BranchUsersViewModelData branchUsersViewModelData = new BranchUsersViewModelData();
                var allDepartments = db.Department.ToList();

                // Get the branch name once
                string branchName = db.BranchLocation
                                      .Where(b => b.BranchId == searchRequest.BranchId)
                                      .Select(b => b.BranchLocationName)
                                      .FirstOrDefault() ?? "N/A";

                // Filter employees assigned to the branch
                IQueryable<Employee> employees = db.Employee
                    .Where(usr =>
                        usr.Status != (int)StatusEnum.Deleted &&
                        ("," + usr.BranchLocationIds + ",").Contains("," + searchRequest.BranchId.ToString() + ","))
                    .OrderBy(usr => usr.FirstName + " " + usr.LastName);

                // Project to ViewModel
                IQueryable<BranchUsersViewModel> branchUsersViewModel = employees
                    .AsEnumerable()
                    .Select(usr =>
                    {
                        var departmentNames = new List<string>();
                        if (!string.IsNullOrEmpty(usr.DepartmentIds))
                        {
                            var deptIds = usr.DepartmentIds.Split(',').Select(Guid.Parse).ToList();

                            departmentNames = allDepartments
                                .Where(d => deptIds.Contains(d.DepartmentId))
                                .Select(d => d.DepartmentName)
                                .ToList();
                        }

                        return new BranchUsersViewModel
                        {
                            UserId = usr.ID,
                            RoleNames = (from ua in db.UserRoleMapping
                                         join r in db.Role on ua.RoleId equals r.RoleId
                                         where ua.UserId == usr.ID
                                         select r.RoleName).ToList(),
                            BranchName = branchName,
                            DepartmentName = string.Join(", ", departmentNames),
                            Name = usr.FirstName + " " + usr.LastName
                        };
                    })
                    .AsQueryable();

                // Apply search
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    branchUsersViewModel = branchUsersViewModel.Where(e =>
                        e.BranchName.ToLower().Contains(searchTextLower) ||
                        e.Name.ToLower().Contains(searchTextLower) ||
                        (!string.IsNullOrEmpty(e.DepartmentName) && e.DepartmentName.ToLower().Contains(searchTextLower)) ||
                        (!string.IsNullOrEmpty(e.RoleName) && e.RoleName.ToLower().Contains(searchTextLower)));
                }

                // Apply filters, sorting, paging
                branchUsersViewModel = branchUsersViewModel.ApplyFiltering(searchRequest.request.Filters);
                branchUsersViewModelData.Total = branchUsersViewModel.Count();
                branchUsersViewModel = branchUsersViewModel.ApplySorting(searchRequest.request.Sorts);
                branchUsersViewModel = branchUsersViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                branchUsersViewModelData.Data = branchUsersViewModel.ToList();

                response.Data = branchUsersViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo GetBranchUsers - {ex}");
                return new ApiResponseModel
                {
                    Code = (int)HttpStatusCode.InternalServerError,
                    Message = "An error occurred while retrieving branch users."
                };
            }
        }
        public ApiResponseModel GetBranchLocation(long branchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BranchLocationViewModel branchLocationViewModel = (from b in db.BranchLocation
                                                                   where b.Status != (int)StatusEnum.Deleted
                                                                   && b.BranchId == branchId
                                                                   let userEmail = db.Employee.FirstOrDefault(p =>
                                                                       p.Status != (int)StatusEnum.Deleted &&
                                                                       ("," + p.BranchLocationIds + ",").Contains("," + b.BranchId.ToString() + ","))
                                                                   select new BranchLocationViewModel()
                                                                   {
                                                                       BranchId = b.BranchId,
                                                                       BranchProfileName = b.BranchLocationName,
                                                                       Address = b.Address,
                                                                       StateId = b.StateId,
                                                                       CountyId = b.CountyId,
                                                                       CityId = b.CityId,
                                                                       ZipCode = b.ZipCode,
                                                                       Note = b.Note,
                                                                       //BranchAdminId = b.BranchAdminId,
                                                                       PhoneNumber = b.PhoneNumber,
                                                                       DefaultCurrencyId = b.DefaultCurrencyId,
                                                                       TimezoneId = b.TimezoneId,
                                                                       CreatedBy = b.CreatedBy,
                                                                       CreatedDate = b.CreatedDate,
                                                                       UpdatedBy = b.UpdatedBy,
                                                                       UpdatedDate = b.UpdatedDate,
                                                                       Status = b.Status
                                                                   }).FirstOrDefault();
                if (branchLocationViewModel != null)
                {
                    branchLocationViewModel.CustomerIds = (from am in db.BranchLocationCustomerMapping
                                                           where am.BranchId == branchLocationViewModel.BranchId
                                                           select am.CustomerId).ToList();

                    //User branchAdmin = db.Users.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ID == branchLocationViewModel.BranchAdminId);
                    //if (branchAdmin != null)
                    //{
                    //    branchLocationViewModel.BranchAdminUserEmail = branchAdmin.EmailId;
                    //    branchLocationViewModel.BranchAdminUserName = branchAdmin.UserName;
                    //}
                    branchLocationViewModel.ListofStates = (from r in db.StateMaster
                                                            where r.Status == (int)StatusEnum.Active
                                                            orderby r.StateName ascending
                                                            select new SelectListItem()
                                                            {
                                                                Text = r.StateName,
                                                                Value = r.StateId.ToString(),
                                                            }).ToList();
                    branchLocationViewModel.ListOfCounty = (from lm in db.CountyMaster
                                                            orderby lm.CountyName
                                                            where lm.StateId == branchLocationViewModel.StateId
                                                            select new SelectListItem
                                                            {
                                                                Text = lm.CountyName,
                                                                Value = lm.CountyId.ToString(),
                                                            }).ToList();
                    branchLocationViewModel.ListOfCity = (from ctm in db.CityMaster
                                                          orderby ctm.CityName
                                                          where ctm.CountyId == branchLocationViewModel.CountyId
                                                          select new SelectListItem
                                                          {
                                                              Text = ctm.CityName,
                                                              Value = ctm.CityId.ToString(),
                                                          }).ToList();
                    branchLocationViewModel.ListOfCustomer = (from cus in db.Customer
                                                              where cus.Status == (int)StatusEnum.Active
                                                              orderby cus.CustomerName ascending
                                                              select new SelectListItem()
                                                              {
                                                                  Text = cus.CustomerName,
                                                                  Value = cus.CustomerId.ToString(),
                                                              }).ToList();
                    branchLocationViewModel.ListOfDefaultCurrency = (from cm in db.CurrencyMaster
                                                                     orderby cm.Country
                                                                     select new SelectListItem()
                                                                     {
                                                                         Text = cm.Country + "(" + cm.Code + ")",
                                                                         Value = cm.Id.ToString(),
                                                                     }).ToList();
                    branchLocationViewModel.ListOfTimezone = CommonMethods.TimezoneList();

                    branchLocationViewModel.BillingTypeIds = (from am in db.BilingTypeBranchMapping
                                                              where am.BranchId == branchLocationViewModel.BranchId
                                                              select am.BilingTypeId).ToList();
                    branchLocationViewModel.JobTypeIds = (from am in db.JobClassTypeBranchMapping
                                                          where am.BranchId == branchLocationViewModel.BranchId
                                                          select am.JobClassTypeId).ToList();
                    branchLocationViewModel.ItemClassIds = (from am in db.ItemClassBranchMapping
                                                            where am.BranchId == branchLocationViewModel.BranchId
                                                            select am.ItemClassId).ToList();
                    branchLocationViewModel.ListOfBillingType = (from cus in db.FieldTicketBilingType
                                                                 where cus.Status == (int)StatusEnum.Active
                                                                 orderby cus.BilingTypeName ascending
                                                                 select new SelectListItem()
                                                                 {
                                                                     Text = cus.BilingTypeName,
                                                                     Value = cus.BilingTypeId.ToString(),
                                                                 }).ToList();
                    branchLocationViewModel.ListOfJobType = (from cus in db.JobClassType
                                                             where cus.Status == (int)StatusEnum.Active
                                                             orderby cus.JobClassTypeName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = cus.JobClassTypeName,
                                                                 Value = cus.JobClassTypeId.ToString(),
                                                             }).ToList();
                    branchLocationViewModel.ListOfItemClass = (from cus in db.ItemClass
                                                               where cus.Status == (int)StatusEnum.Active
                                                               orderby cus.ItemClassName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = cus.ItemClassName,
                                                                   Value = cus.ItemClassId.ToString(),
                                                               }).ToList();

                    foreach (long selectedValue in branchLocationViewModel.CustomerIds)
                    {
                        foreach (SelectListItem item in branchLocationViewModel.ListOfCustomer)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    foreach (Guid selectedValue in branchLocationViewModel.BillingTypeIds)
                    {
                        foreach (SelectListItem item in branchLocationViewModel.ListOfBillingType)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    foreach (Guid selectedValue in branchLocationViewModel.JobTypeIds)
                    {
                        foreach (SelectListItem item in branchLocationViewModel.ListOfJobType)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    foreach (long selectedValue in branchLocationViewModel.ItemClassIds)
                    {
                        foreach (SelectListItem item in branchLocationViewModel.ListOfItemClass)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }
                    response.Data = branchLocationViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo GetBranchLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public async Task<ApiResponseModel> SaveBranchLocation(BranchLocationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BranchLocation branchLocation;
                if (request.BranchId > 0)//Update
                {
                    branchLocation = db.BranchLocation.FirstOrDefault(p => p.BranchId == request.BranchId);
                    branchLocation.UpdatedBy = request.UpdatedBy;
                    branchLocation.UpdatedDate = request.UpdatedDate;
                    db.Entry(branchLocation).State = EntityState.Modified;

                    #region Delete & Insert  BranchLocationCustomerMapping

                    List<BranchLocationCustomerMapping> oldBranchLocationCustomerMappingList = db.BranchLocationCustomerMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                    if (oldBranchLocationCustomerMappingList != null && oldBranchLocationCustomerMappingList.Count > 0)
                    {
                        db.BranchLocationCustomerMapping.RemoveRange(oldBranchLocationCustomerMappingList);
                    }
                    if (request.CustomerIds != null)
                    {
                        List<BranchLocationCustomerMapping> branchLocationCustomerMappings = request.CustomerIds.Select(p => new BranchLocationCustomerMapping
                        {
                            BranchId = branchLocation.BranchId,
                            CustomerId = p,
                        }).ToList();
                        if (branchLocationCustomerMappings != null && branchLocationCustomerMappings.Count > 0)
                        {
                            db.BranchLocationCustomerMapping.AddRange(branchLocationCustomerMappings);
                        }
                    }
                    #endregion

                    #region Delete & Insert  JobClassTypeBranchMapping

                    List<JobClassTypeBranchMapping> oldBranchLocationJobTMappingList = db.JobClassTypeBranchMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                    if (oldBranchLocationJobTMappingList != null && oldBranchLocationJobTMappingList.Count > 0)
                    {
                        db.JobClassTypeBranchMapping.RemoveRange(oldBranchLocationJobTMappingList);
                    }
                    if (request.JobTypeIds != null)
                    {
                        List<JobClassTypeBranchMapping> branchLocationJobTMappings = request.JobTypeIds.Select(p => new JobClassTypeBranchMapping
                        {
                            BranchId = branchLocation.BranchId,
                            JobClassTypeId = p,
                        }).ToList();
                        if (branchLocationJobTMappings != null && branchLocationJobTMappings.Count > 0)
                        {
                            db.JobClassTypeBranchMapping.AddRange(branchLocationJobTMappings);
                        }
                    }
                    #endregion

                    #region Delete & Insert  BilingTypeBranchMapping

                    List<BilingTypeBranchMapping> oldBranchLocationBillTMappingList = db.BilingTypeBranchMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                    if (oldBranchLocationBillTMappingList != null && oldBranchLocationBillTMappingList.Count > 0)
                    {
                        db.BilingTypeBranchMapping.RemoveRange(oldBranchLocationBillTMappingList);
                    }
                    if (request.BillingTypeIds != null)
                    {
                        List<BilingTypeBranchMapping> branchLocationBilltMappings = request.BillingTypeIds.Select(p => new BilingTypeBranchMapping
                        {
                            BranchId = branchLocation.BranchId,
                            BilingTypeId = p,
                        }).ToList();
                        if (branchLocationBilltMappings != null && branchLocationBilltMappings.Count > 0)
                        {
                            db.BilingTypeBranchMapping.AddRange(branchLocationBilltMappings);
                        }
                    }
                    #endregion

                    #region Delete & Insert  ItemClassBranchMapping

                    List<ItemClassBranchMapping> oldBranchLocationICMappingList = db.ItemClassBranchMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                    if (oldBranchLocationICMappingList != null && oldBranchLocationICMappingList.Count > 0)
                    {
                        db.ItemClassBranchMapping.RemoveRange(oldBranchLocationICMappingList);
                    }
                    if (request.ItemClassIds != null)
                    {
                        List<ItemClassBranchMapping> branchLocationICMappings = request.ItemClassIds.Select(p => new ItemClassBranchMapping
                        {
                            BranchId = branchLocation.BranchId,
                            ItemClassId = p,
                        }).ToList();
                        if (branchLocationICMappings != null && branchLocationICMappings.Count > 0)
                        {
                            db.ItemClassBranchMapping.AddRange(branchLocationICMappings);
                        }
                    }
                    #endregion
                }
                else //Insert
                {
                    branchLocation = new BranchLocation
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.BranchLocation.Add(branchLocation);
                }
                branchLocation.BranchLocationName = request.BranchProfileName;
                branchLocation.Address = request.Address;
                branchLocation.StateId = request.StateId;
                branchLocation.CityId = request.CityId;
                branchLocation.CountyId = request.CountyId;
                branchLocation.ZipCode = request.ZipCode;
                branchLocation.Note = request.Note;
                //branchLocation.BranchAdminId = request.BranchAdminId;
                branchLocation.DefaultCurrencyId = request.DefaultCurrencyId;
                branchLocation.TimezoneId = request.TimezoneId;
                branchLocation.PhoneNumber = request.PhoneNumber;
                db.SaveChanges();

                if (request.BranchId == 0)
                {
                    #region Insert In  BranchLocationCustomerMapping
                    if (request.CustomerIds != null)
                    {
                        List<BranchLocationCustomerMapping> branchLocationCustomerMappings = request.CustomerIds.Select(p => new BranchLocationCustomerMapping
                        {
                            BranchId = branchLocation.BranchId,
                            CustomerId = p,
                        }).ToList();
                        if (branchLocationCustomerMappings != null && branchLocationCustomerMappings.Count > 0)
                        {
                            db.BranchLocationCustomerMapping.AddRange(branchLocationCustomerMappings);
                        }
                        db.SaveChanges();
                    }
                    #endregion
                }

                if (request.BranchId == 0)
                {
                    #region Insert In  JobClassTypeBranchMapping
                    if (request.JobTypeIds != null)
                    {
                        List<JobClassTypeBranchMapping> branchLocationJTMappings = request.JobTypeIds.Select(p => new JobClassTypeBranchMapping
                        {
                            BranchId = branchLocation.BranchId,
                            JobClassTypeId = p,
                        }).ToList();
                        if (branchLocationJTMappings != null && branchLocationJTMappings.Count > 0)
                        {
                            db.JobClassTypeBranchMapping.AddRange(branchLocationJTMappings);
                        }
                        db.SaveChanges();
                    }
                    #endregion
                }

                if (request.BranchId == 0)
                {
                    #region Insert In  BilingTypeBranchMapping
                    if (request.BillingTypeIds != null)
                    {
                        List<BilingTypeBranchMapping> branchLocationBTMappings = request.BillingTypeIds.Select(p => new BilingTypeBranchMapping
                        {
                            BranchId = branchLocation.BranchId,
                            BilingTypeId = p,
                        }).ToList();
                        if (branchLocationBTMappings != null && branchLocationBTMappings.Count > 0)
                        {
                            db.BilingTypeBranchMapping.AddRange(branchLocationBTMappings);
                        }
                        db.SaveChanges();
                    }
                    #endregion
                }

                if (request.BranchId == 0)
                {
                    #region Insert In  ItemClassBranchMapping
                    if (request.ItemClassIds != null)
                    {
                        List<ItemClassBranchMapping> branchLocationICMappings = request.ItemClassIds.Select(p => new ItemClassBranchMapping
                        {
                            BranchId = branchLocation.BranchId,
                            ItemClassId = p,
                        }).ToList();
                        if (branchLocationICMappings != null && branchLocationICMappings.Count > 0)
                        {
                            db.ItemClassBranchMapping.AddRange(branchLocationICMappings);
                        }
                        db.SaveChanges();
                    }
                    #endregion
                }

                bool IsSyncWithQuickbook = false;
                string SyncBranchLocation = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbBranchLOcation")?.Value;
                IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncBranchLocation) ?
                                        bool.Parse(SyncBranchLocation) : false;
                if (IsSyncWithQuickbook)
                {
                    _quickbookRepository.SyncBranchLocationWithQuickBooks(branchLocation);
                }
                response.Message = $"Branch Location {CommonString.SaveMsg}";
                response.Data = branchLocation.BranchId;

                bool IsSyncWithloc = false;
                string Syncloc = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCLocation")?.Value;
                IsSyncWithloc = !string.IsNullOrEmpty(Syncloc) ?
                                        bool.Parse(Syncloc) : false;
                if (IsSyncWithloc)
                {

                    var apiResponse = await _BillDotComRepository.LocationsSaveBillCom(request, branchLocation.BillComId);
                    if (!string.IsNullOrEmpty(apiResponse?.response_data?.id))
                    {
                        branchLocation.BillComId = apiResponse?.response_data?.id;
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo SaveBranchLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Branch Location {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public async Task<ApiResponseModel> DeleteBranchLocation(long branchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.BranchId == branchId);
                if (branchLocation != null)
                {
                    #region Delete   BranchLocationCustomerMapping

                    List<BranchLocationCustomerMapping> oldBranchLocationCustomerMappingList = db.BranchLocationCustomerMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                    if (oldBranchLocationCustomerMappingList != null && oldBranchLocationCustomerMappingList.Count > 0)
                    {
                        db.BranchLocationCustomerMapping.RemoveRange(oldBranchLocationCustomerMappingList);
                    }
                    #endregion

                    #region Delete   JobClassTypeBranchMapping

                    List<JobClassTypeBranchMapping> oldBranchLocationJTMappingList = db.JobClassTypeBranchMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                    if (oldBranchLocationJTMappingList != null && oldBranchLocationJTMappingList.Count > 0)
                    {
                        db.JobClassTypeBranchMapping.RemoveRange(oldBranchLocationJTMappingList);
                    }
                    #endregion

                    #region Delete   BilingTypeBranchMapping

                    List<BilingTypeBranchMapping> oldBranchLocationBTMappingList = db.BilingTypeBranchMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                    if (oldBranchLocationBTMappingList != null && oldBranchLocationBTMappingList.Count > 0)
                    {
                        db.BilingTypeBranchMapping.RemoveRange(oldBranchLocationBTMappingList);
                    }
                    #endregion

                    #region Delete   ItemClassBranchMapping

                    List<ItemClassBranchMapping> oldBranchLocationICMappingList = db.ItemClassBranchMapping.Where(p => p.BranchId == branchLocation.BranchId).ToList();
                    if (oldBranchLocationICMappingList != null && oldBranchLocationICMappingList.Count > 0)
                    {
                        db.ItemClassBranchMapping.RemoveRange(oldBranchLocationICMappingList);
                    }
                    #endregion

                    branchLocation.Status = (int)StatusEnum.Deleted;
                    db.Entry(branchLocation).State = EntityState.Modified;
                    db.SaveChanges();

                    bool IsSyncWithQuickbook = false;
                    string SyncBranchLocation = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbBranchLOcation")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncBranchLocation) ?
                                            bool.Parse(SyncBranchLocation) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.DeleteQuickBookDepartment(branchLocation.QuickBookId);
                    }

                    bool IsSyncWithloc = false;
                    string Syncloc = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCLocation")?.Value;
                    IsSyncWithloc = !string.IsNullOrEmpty(Syncloc) ?
                                            bool.Parse(Syncloc) : false;
                    if (IsSyncWithloc)
                    {
                        await _BillDotComRepository.LocationsDeleteBillCom(branchLocation.BillComId);
                    }

                    response.Data = branchLocation.BranchId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo DeleteBranchLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateBranchLocation(string branchLocationName, long branchId)
        {
            try
            {
                bool Isdup = false;
                if (branchId > 0)
                    Isdup = db.BranchLocation.Any(p => p.BranchLocationName == branchLocationName && p.BranchId != branchId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.BranchLocation.Any(p => p.BranchLocationName == branchLocationName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo IsDuplicateBranchLocation - {ex}");
                return false;
            }
        }

        public BranchLocationViewModel Add()
        {
            try
            {
                BranchLocationViewModel branchLocationViewModel = new BranchLocationViewModel
                {
                    ListofStates = (from sm in db.StateMaster
                                    where sm.Status == (int)StatusEnum.Active
                                    orderby sm.StateName
                                    select new SelectListItem()
                                    {
                                        Text = sm.StateName,
                                        Value = sm.StateId.ToString(),
                                    }).ToList(),
                    ListOfCustomer = (from cus in db.Customer
                                      where cus.Status == (int)StatusEnum.Active
                                      orderby cus.CustomerName ascending
                                      select new SelectListItem()
                                      {
                                          Text = cus.CustomerName,
                                          Value = cus.CustomerId.ToString(),
                                      }).ToList(),
                    ListOfDefaultCurrency = (from cm in db.CurrencyMaster
                                             orderby cm.Country
                                             select new SelectListItem()
                                             {
                                                 Text = cm.Country + "(" + cm.Code + ")",
                                                 Value = cm.Id.ToString(),
                                             }).ToList(),
                    ListOfBillingType = (from cus in db.FieldTicketBilingType
                                         where cus.Status == (int)StatusEnum.Active
                                         orderby cus.BilingTypeName ascending
                                         select new SelectListItem()
                                         {
                                             Text = cus.BilingTypeName,
                                             Value = cus.BilingTypeId.ToString(),
                                         }).ToList(),
                    ListOfJobType = (from cus in db.JobClassType
                                     where cus.Status == (int)StatusEnum.Active
                                     orderby cus.JobClassTypeName ascending
                                     select new SelectListItem()
                                     {
                                         Text = cus.JobClassTypeName,
                                         Value = cus.JobClassTypeId.ToString(),
                                     }).ToList(),
                    ListOfItemClass = (from cus in db.ItemClass
                                       where cus.Status == (int)StatusEnum.Active
                                       orderby cus.ItemClassName ascending
                                       select new SelectListItem()
                                       {
                                           Text = cus.ItemClassName,
                                           Value = cus.ItemClassId.ToString(),
                                       }).ToList(),
                    ListOfTimezone = CommonMethods.TimezoneList()
                };
                return branchLocationViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo Add - {ex}");
                return null;
            }
        }

        //public ApiResponseModel GetBranchAdmin(Guid userId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        BranchAdminViewModel branchAdminViewModel = (from u in db.Users
        //                                                     where u.Status != (int)StatusEnum.Deleted
        //                                                      && u.ID == userId
        //                                                     select new BranchAdminViewModel
        //                                                     {
        //                                                         BranchId = u.BranchLocationId,
        //                                                         UserEmail = u.EmailId,
        //                                                         UserName = u.UserName
        //                                                     }).FirstOrDefault();
        //        if (branchAdminViewModel != null)
        //        {
        //            response.Data = branchAdminViewModel;
        //            response.Message = "GetBranchAdmin success.";
        //        }
        //        else
        //        {
        //            response.Code = (int)HttpStatusCode.NotFound;
        //            response.Message = CommonString.NoRecordFound;
        //        }
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"BranchLocationRepo GetBranchAdmin - {ex }");
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = $"GetBranchAdmin failed.";
        //    }
        //    return response;
        //}


        public ApiResponseModel BranchLocationBrnachNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from b in db.BranchLocation
                                    where b.Status != (int)StatusEnum.Deleted
                                    orderby b.BranchLocationName ascending
                                    select new SelectListItem()
                                    {
                                        Text = b.BranchLocationName.Trim(),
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
                    response.Message = " BranchLocationBrnachNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo BranchLocationBrnachNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BranchLocationBrnachNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel BranchLocationCityFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from b in db.BranchLocation
                                    join a in db.StateMaster on b.StateId equals a.StateId into aa
                                    from sm in aa.DefaultIfEmpty()
                                    join d in db.CountyMaster on b.CountyId equals d.CountyId into dd
                                    from counm in dd.DefaultIfEmpty()
                                    join c in db.CityMaster on b.CityId equals c.CityId into cc
                                    from cm in cc.DefaultIfEmpty()
                                    where b.Status != (int)StatusEnum.Deleted
                                    orderby b.BranchLocationName ascending
                                    select new SelectListItem()
                                    {
                                        Text = cm.CityName.Trim(),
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
                    response.Message = " BranchLocationCityFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo BranchLocationCityFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BranchLocationCityFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel BranchUserNameFilter(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from usr in db.Employee
                                    where usr.Status != (int)StatusEnum.Deleted && ("," + usr.BranchLocationIds + ",").Contains("," + branchLocationId.ToString() + ",")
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
                    response.Message = " BranchUserNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo BranchUserNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BranchUserNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel BranchUserDepartmentNameFilter(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var allDepartments = db.Department.ToList();

                var ListOfFilter = db.Employee
                    .Where(usr => usr.Status != (int)StatusEnum.Deleted &&
                                  ("," + usr.BranchLocationIds + ",").Contains("," + branchLocationId.ToString() + ","))
                    .AsEnumerable()
                    .SelectMany(usr =>
                    {
                        if (string.IsNullOrEmpty(usr.DepartmentIds))
                            return new List<SelectListItem>();

                        var deptIds = usr.DepartmentIds.Split(',').Select(long.Parse).Distinct().ToList();

                        return allDepartments
                            .Where(d => deptIds.Contains(Convert.ToInt64(d.DepartmentId.ToString())))
                            .Select(d => new SelectListItem
                            {
                                Text = d.DepartmentName
                            });
                    })
                    .GroupBy(item => item.Text)
                    .Select(g => g.First())
                    .ToList();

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
                    response.Message = " BranchUserDepartmentNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo BranchUserDepartmentNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BranchUserDepartmentNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel BranchUserBranchNameFilter(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string branchIdStr = branchLocationId.ToString();

                // Load employees matching basic conditions (status and BranchLocationIds not null)
                var employeesRaw = db.Employee
                    .Where(usr => usr.Status != (int)StatusEnum.Deleted && usr.BranchLocationIds != null)
                    .ToList();  // Execute SQL and bring data into memory

                // Now filter in-memory using Split()
                var employees = employeesRaw
                    .Where(usr => usr.BranchLocationIds.Split(',').Contains(branchIdStr))
                    .ToList();


                // Get distinct branch locations matching the branchLocationId (usually one)
                var branchLocations = db.BranchLocation
                    .Where(b => b.Status != (int)StatusEnum.Deleted &&
                                b.BranchId == branchLocationId)
                    .ToList();

                // Now prepare the list by matching branch locations found from above
                var ListOfFilter = (from branch in branchLocations
                                    select new SelectListItem()
                                    {
                                        Text = branch.BranchLocationName,
                                        Value = branch.BranchId.ToString()
                                    }).Distinct().ToList();

                if (ListOfFilter == null || !ListOfFilter.Any())
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "BranchUserBranchNameFilter Success.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo BranchUserBranchNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BranchUserBranchNameFilter failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel AssignEmployeesToBranch(AssignBranchUsersRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                var employees = db.Employee
                                  .Where(e => request.EmployeeIds.Contains(e.ID))
                                  .ToList();

                var alreadyAssigned = new List<string>();
                var updatedEmployees = new List<Employee>();

                foreach (var emp in employees)
                {
                    var branchIds = emp.BranchLocationIds?.Split(',').ToList() ?? new List<string>();

                    if (branchIds.Contains(request.BranchId.ToString()))
                    {
                        alreadyAssigned.Add($"{emp.FirstName} {emp.LastName}");
                        continue;
                    }

                    branchIds.Add(request.BranchId.ToString());
                    emp.BranchLocationIds = string.Join(",", branchIds);
                    emp.UpdatedDate = DateTime.Now;

                    updatedEmployees.Add(emp);
                }

                if (updatedEmployees.Any())
                {
                    db.SaveChanges();
                }

                if (alreadyAssigned.Any())
                {
                    response.Code = (int)HttpStatusCode.OK;
                    response.Message = $"Some employees were already assigned to the branch: {string.Join(", ", alreadyAssigned)}.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.OK;
                    response.Message = "Employees successfully assigned to branch.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BranchLocationRepo AssignEmployeesToBranch - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }

            return response;
        }
    }
}
