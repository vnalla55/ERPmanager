using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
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

namespace Rogue.API.Repository
{
    public interface IVendorUserRepo
    {
        /// <summary>
        /// Get vendor users from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <param name="vendorId">The vendor identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorsUsers(SearchRequestModel searchRequest, long vendorId);

        /// <summary>
        /// Get vendor user by perticular user id from database.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetVendorUser(Guid userId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddVendorUser();

        /// <summary>
        /// Insert or update vendor user in database.
        /// </summary>
        /// <param name="request"> <see cref="VendorUserViewModel"/>The VendorUser model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveVendorUser(VendorUserViewModel request, long currentVendorId);

        /// <summary>
        /// Check vendor user email duplicate exist or not in database
        /// </summary>
        /// <param name="emailId">The emailid identifier.</param>
        /// <param name="Id">The vendor user identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateEmailId(string emailId, Guid Id);

    }

    public class VendorUserRepo : IVendorUserRepo
    {
        private readonly ILogger<VendorUserRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public VendorUserRepo(ILogger<VendorUserRepo> logger, IConfiguration configuration, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _configuration = configuration;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetVendorsUsers(SearchRequestModel searchRequest,long vendorId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                VendorUsersListViewModelData vendorUsersListViewModelData = new VendorUsersListViewModelData();
                IQueryable<VendorUsersListViewModel> vendorUsersListViewModel = (from vu in db.VendorUser
                                                                                 join a in db.StateMaster on vu.StateId equals a.StateId into aa
                                                                                 from sm in aa.DefaultIfEmpty()
                                                                                 join b in db.CountyMaster on vu.CountyId equals b.CountyId into bb
                                                                                 from cm in bb.DefaultIfEmpty()
                                                                                 join c in db.CityMaster on vu.CityId equals c.CityId into cc
                                                                                 from cim in cc.DefaultIfEmpty()
                                                                                 where vu.Status != (int)StatusEnum.Deleted && vu.VendorId == vendorId
                                                                                 select new VendorUsersListViewModel()
                                                                                 {
                                                                                     Id = vu.Id,
                                                                                     FullName = vu.FirstName + ' ' + vu.LastName,
                                                                                     PhoneNumber = vu.PhoneNumber,
                                                                                     Email = vu.Email,
                                                                                     City = cim.CityName,
                                                                                     County = cm.CountyName,
                                                                                     State = sm.StateName,
                                                                                     StateId = vu.StateId,
                                                                                     CountyId = vu.CountyId,
                                                                                     CityId = vu.CityId,
                                                                                     ZipCode = vu.ZipCode,
                                                                                     Status = vu.Status,
                                                                                     UserRoleNames = (from ur in db.VendorUserRoleMapping
                                                                                                      join rn in db.VendorUserRole on ur.VendorRoleId equals rn.VendorRoleId into aa
                                                                                                      from role in aa.DefaultIfEmpty()
                                                                                                      where ur.VendorUserId == vu.Id
                                                                                                      select role.RoleName).ToList()
                                                                                 });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    List<VendorUsersListViewModel> vendorUserList = vendorUsersListViewModel.ToList();
                    vendorUserList = vendorUserList.Where(p => p.FullName.ToLower().Contains(searchTextLower) ||
                                                                         p.PhoneNumber.ToLower().Contains(searchTextLower) ||
                                                                         p.Email.ToLower().Contains(searchTextLower) ||
                                                                         (p.City != null && p.City.ToLower().Contains(searchTextLower)) ||
                                                                         (p.State != null && p.State.ToLower().Contains(searchTextLower)) ||
                                                                         (p.County != null && p.County.ToLower().Contains(searchTextLower)) ||
                                                                         (p.ZipCode != null && p.ZipCode.ToLower().Contains(searchTextLower)) ||
                                                                         (p.StatusText != null && p.StatusText.ToLower().Contains(searchTextLower)) ||
                                                                         (p.DisplayVendorUserRoleNames != null && p.DisplayVendorUserRoleNames.ToLower().Contains(searchTextLower))
                                                                        ).ToList();
                    vendorUsersListViewModel = vendorUserList.AsQueryable<VendorUsersListViewModel>();
                }
                vendorUsersListViewModel = vendorUsersListViewModel.ApplyFiltering(searchRequest.request.Filters);
                vendorUsersListViewModelData.Total = vendorUsersListViewModel.Count();
                vendorUsersListViewModel = vendorUsersListViewModel.ApplySorting(searchRequest.request.Sorts);
                vendorUsersListViewModel = vendorUsersListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                vendorUsersListViewModelData.Data = vendorUsersListViewModel.ToList();
                response.Data = vendorUsersListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorRepo GetVendorsUsers - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetVendorUser(Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorUserViewModel vendorUserViewModel = (from vu in db.VendorUser
                                                           where vu.Id == userId
                                                           select new VendorUserViewModel()
                                                           {
                                                               Id = vu.Id,
                                                               FirstName = vu.FirstName,
                                                               LastName = vu.LastName,
                                                               Email = vu.Email,
                                                               PhoneNumber = vu.PhoneNumber,
                                                               Address = vu.Address,
                                                               //City = vu.City,
                                                               //State = vu.State,
                                                               StateId = vu.StateId,
                                                               CountyId = vu.CountyId,
                                                               CityId = vu.CityId,
                                                               //Country = vu.Country,
                                                               ZipCode = vu.ZipCode,
                                                               CreatedBy = vu.CreatedBy,
                                                               CreatedDate = vu.CreatedDate,
                                                               UpdatedBy = vu.UpdatedBy,
                                                               UpdatedDate = vu.UpdatedDate,
                                                               Status = vu.Status,
                                                           }).FirstOrDefault();
                if (vendorUserViewModel != null)
                {
                    vendorUserViewModel.ListOfState = (from lm in db.StateMaster
                                                       orderby lm.StateName
                                                       select new SelectListItem
                                                       {
                                                           Text = lm.StateName,
                                                           Value = lm.StateId.ToString(),
                                                       }).ToList();
                    vendorUserViewModel.ListOfCounty = (from cm in db.CountyMaster
                                                        orderby cm.CountyName
                                                        where cm.StateId == vendorUserViewModel.StateId
                                                        select new SelectListItem
                                                        {
                                                            Text = cm.CountyName,
                                                            Value = cm.CountyId.ToString(),
                                                        }).ToList();
                    vendorUserViewModel.ListOfCity = (from ctm in db.CityMaster
                                                      orderby ctm.CityName
                                                      where ctm.CountyId == vendorUserViewModel.CountyId
                                                      select new SelectListItem
                                                      {
                                                          Text = ctm.CityName,
                                                          Value = ctm.CityId.ToString(),
                                                      }).ToList();
                    vendorUserViewModel.ListOfStatus = (from r in db.Status
                                                        where r.Description != "Deleted"
                                                        orderby r.Description ascending
                                                        select new SelectListItem()
                                                        {
                                                            Text = r.Description,
                                                            Value = r.StatusID.ToString(),
                                                        }).ToList();
                    vendorUserViewModel.VendorUserRoleMappingViewModels = (from ur in db.VendorUserRoleMapping
                                                                           where ur.VendorUserId == vendorUserViewModel.Id
                                                                           select new VendorUserRoleMappingViewModel
                                                                           {
                                                                               Id = ur.Id,
                                                                               VendorRoleId = ur.VendorRoleId,
                                                                               VendorUserId = ur.VendorUserId
                                                                           }).ToList();
                    vendorUserViewModel.ListOfVendorUserRole = (from r in db.VendorUserRole
                                                                where r.Status == (int)StatusEnum.Active
                                                                orderby r.RoleName ascending
                                                                select new SelectListItem()
                                                                {
                                                                    Text = r.RoleName,
                                                                    Value = r.VendorRoleId.ToString(),
                                                                }).ToList();
                    vendorUserViewModel.VendorUserRoleIds = (from ur in db.VendorUserRoleMapping
                                                             where ur.VendorUserId == vendorUserViewModel.Id
                                                             select ur.VendorRoleId.ToString()).ToList();
                    vendorUserViewModel.VendorUserRoleNames = (from ur in db.VendorUserRoleMapping
                                                               join rn in db.VendorUserRole on ur.VendorRoleId equals rn.VendorRoleId into aa
                                                               from role in aa.DefaultIfEmpty()
                                                               where ur.VendorUserId == vendorUserViewModel.Id
                                                               select role.RoleName).ToList();
                    foreach (string selectedValue in vendorUserViewModel.VendorUserRoleIds)
                    {
                        foreach (SelectListItem item in vendorUserViewModel.ListOfVendorUserRole)
                        {
                            if (item.Value == selectedValue)
                                item.Selected = true;
                        }
                    }
                    response.Data = vendorUserViewModel;
                    response.Message = "GetVendorUser Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorUserRepo GetVendorUser - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetVendorUser failed.";
            }
            return response;
        }

        public ApiResponseModel AddVendorUser()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorUserViewModel vendorUserViewModel = new VendorUserViewModel
                {
                    ListOfVendorUserRole = (from r in db.VendorUserRole
                                            where r.Status == (int)StatusEnum.Active
                                            orderby r.RoleName ascending
                                            select new SelectListItem()
                                            {
                                                Text = r.RoleName,
                                                Value = r.VendorRoleId.ToString(),
                                            }).ToList(),
                    ListOfState = (from r in db.StateMaster
                                   where r.Status == (int)StatusEnum.Active
                                   orderby r.StateName ascending
                                   select new SelectListItem()
                                   {
                                       Text = r.StateName,
                                       Value = r.StateId.ToString(),
                                   }).ToList(),
                    ListOfStatus = (from r in db.Status
                                    where r.Description != "Deleted"
                                    orderby r.Description ascending
                                    select new SelectListItem()
                                    {
                                        Text = r.Description,
                                        Value = r.StatusID.ToString(),
                                    }).ToList()
                };
                response.Data = vendorUserViewModel;
                response.Message = "AddVendorUser Success.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorUserRepo AddVendorUser - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "AddVendorUser failed.";
            }
            return response;
        }

        public ApiResponseModel SaveVendorUser(VendorUserViewModel request, long currentVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    VendorUser vendorUser;
                    if (request.Id != Guid.Empty)
                    {
                        vendorUser = db.VendorUser.FirstOrDefault(p => p.Id == request.Id);
                        vendorUser.UpdatedBy = request.UpdatedBy;
                        vendorUser.UpdatedDate = request.UpdatedDate;
                        db.Entry(vendorUser).State = EntityState.Modified;
                    }
                    else
                    {
                        vendorUser = new VendorUser
                        {
                            Status = (int)StatusEnum.Active,
                            VendorId = currentVendorId,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            Password = CommonMethods.Encrypt(request.Password)
                        };
                        db.VendorUser.Add(vendorUser);
                    }
                    vendorUser.FirstName = request.FirstName;
                    vendorUser.LastName = request.LastName;
                    vendorUser.PhoneNumber = request.PhoneNumber;
                    vendorUser.Email = request.Email;
                    vendorUser.Address = request.Address;
                    //vendorUser.City = request.City;
                    vendorUser.CityId = request.CityId;
                    vendorUser.StateId = request.StateId;
                    vendorUser.CountyId = request.CountyId;
                    //vendorUser.State = request.State;
                    vendorUser.ZipCode = request.ZipCode;
                    //vendorUser.Country = request.Country;
                    db.SaveChanges();
                    if (request.Id != Guid.Empty) //Update
                    {
                        List<VendorUserRoleMapping> oldVendorUserRoleMapping = db.VendorUserRoleMapping.Where(p => p.VendorUserId == vendorUser.Id).ToList();
                        if (oldVendorUserRoleMapping != null && oldVendorUserRoleMapping.Count > 0)
                        {
                            db.VendorUserRoleMapping.RemoveRange(oldVendorUserRoleMapping);
                        }
                    }
                    VendorUserRoleMapping vendorUserRoleMapping;
                    foreach (string roleId in request.VendorUserRoleIds)
                    {
                        vendorUserRoleMapping = new VendorUserRoleMapping
                        {
                            Id = Guid.NewGuid(),
                            VendorUserId = vendorUser.Id,
                            VendorRoleId = Guid.Parse(roleId)
                        };
                        db.VendorUserRoleMapping.Add(vendorUserRoleMapping);
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    response.Data = vendorUser.Id;
                    response.Message = $"User has {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"VendorUserRepo SaveVendorUser - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"User {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorUserRepo SaveVendorUser - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "User didn't saved.";
            }
            return response;
        }

        public bool IsDuplicateEmailId(string emailId, Guid Id)
        {
            try
            {
                bool Isdup = false;
                if (Id != Guid.Empty)
                    Isdup = db.VendorUser.Any(p => p.Email.ToLower() == emailId.ToLower() && p.Id != Id && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.VendorUser.Any(p => p.Email.ToLower() == emailId.ToLower() && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorUserRepo IsDuplicateEmailId - {ex }");
                return false;
            }
        }


    }
}
