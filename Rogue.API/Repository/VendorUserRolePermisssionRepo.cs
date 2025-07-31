using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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
    public interface IVendorUserRolePermisssionRepo
    {
        /// <summary>
        /// Get all vendor user role from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllUserRolePermission(SearchRequestModel searchRequest);

        /// <summary>
        /// Get vendor user role by perticular role id from database.
        /// </summary>
        /// <param name="roleId">The role identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUserRolePermisssion(Guid roleId);

        /// <summary>
        /// Insert or update vendor user role in database.
        /// </summary>
        /// <param name="request"> <see cref="VendorUserRoleViewModel"/>The VendorUserRole model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveRolePermission(VendorUserRoleViewModel request);

        /// <summary>
        /// Delete vendor user role by perticular role id from database.
        /// </summary>
        /// <param name="roleId">The roleId identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteUserRolePermission(Guid roleId);

        /// <summary>
        /// Check vendor user role duplicate exist or not in database
        /// </summary>
        /// <param name="roleName">The role Name identifier.</param>
        /// <param name="roleId">The role identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateRole(string roleName, Guid roleId);
    }

    public class VendorUserRolePermisssionRepo : IVendorUserRolePermisssionRepo
    {
        private readonly ILogger<VendorUserRolePermisssionRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public VendorUserRolePermisssionRepo(ILogger<VendorUserRolePermisssionRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllUserRolePermission(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                VendorUserRoleViewModelData vendorUserRoleViewModelData = new VendorUserRoleViewModelData();
                IQueryable<VendorUserRoleViewModel> vendorUserRoleViewModel = (from e in db.VendorUserRole
                                                                               where e.Status != (int)StatusEnum.Deleted
                                                                               select new VendorUserRoleViewModel()
                                                                               {
                                                                                   VendorRoleId = e.VendorRoleId,
                                                                                   RoleName = e.RoleName,
                                                                                   Description = e.Description,
                                                                                   CreatedBy = e.CreatedBy,
                                                                                   UpdatedBy = e.UpdatedBy,
                                                                                   IsDefaultRole = e.IsDefaultRole,
                                                                                   CreatedDate = e.CreatedDate,
                                                                                   UpdatedDate = e.UpdatedDate,
                                                                                   Status = e.Status
                                                                               });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    vendorUserRoleViewModel = vendorUserRoleViewModel.Where(e => e.RoleName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                                        (e.Description != null && e.Description.ToLower().Contains(searchRequest.searchText.ToLower()))
                                                        );
                }
                vendorUserRoleViewModel = vendorUserRoleViewModel.ApplyFiltering(searchRequest.request.Filters);
                vendorUserRoleViewModelData.Total = vendorUserRoleViewModel.Count();
                vendorUserRoleViewModel = vendorUserRoleViewModel.ApplySorting(searchRequest.request.Sorts);
                vendorUserRoleViewModel = vendorUserRoleViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                vendorUserRoleViewModelData.Data = vendorUserRoleViewModel.ToList();
                response.Data = vendorUserRoleViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorUserRolePermisssionRepo GetAllUserRolePermission - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetUserRolePermisssion(Guid roleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorUserRoleViewModel vendorUserRoleViewModel = (from u in db.VendorUserRole
                                                                   where u.VendorRoleId == roleId
                                                                   select new VendorUserRoleViewModel()
                                                                   {
                                                                       VendorRoleId = u.VendorRoleId,
                                                                       RoleName = u.RoleName,
                                                                       Description = u.Description,
                                                                       CreatedBy = u.CreatedBy,
                                                                       CreatedDate = u.CreatedDate,
                                                                       UpdatedBy = u.UpdatedBy,
                                                                       UpdatedDate = u.UpdatedDate
                                                                   }).FirstOrDefault();
                if (vendorUserRoleViewModel != null)
                {
                    vendorUserRoleViewModel.VendorUserRoleDetailViewModels = (from rd in db.VendorUserRoleDetail
                                                                              where rd.VendorUserRoleId == vendorUserRoleViewModel.VendorRoleId
                                                                              select new VendorUserRoleDetailViewModel()
                                                                              {
                                                                                  Id = rd.Id,
                                                                                  VendorUserRoleId = rd.VendorUserRoleId,
                                                                                  AccessPrivileges = rd.AccessPrivileges,
                                                                                  IsCreate = rd.IsCreate,
                                                                                  IsRead = rd.IsRead,
                                                                                  IsUpdate = rd.IsUpdate,
                                                                                  IsDelete = rd.IsDelete
                                                                              }).ToList();
                    response.Data = vendorUserRoleViewModel;
                    response.Message = "GetUserRolePermisssion Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorUserRolePermisssionRepo GetUserRolePermisssion - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetUserRolePermisssion failed.";
            }
            return response;
        }

        public bool IsDuplicateRole(string roleName, Guid roleId)
        {
            try
            {
                bool Isdup = false;
                if (roleId != Guid.Empty)
                    Isdup = db.VendorUserRole.Any(p => p.RoleName == roleName && p.VendorRoleId != roleId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.VendorUserRole.Any(p => p.RoleName == roleName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorUserRolePermisssionRepo IsDuplicateRole - {ex }");
                return false;
            }
        }

        public ApiResponseModel SaveRolePermission(VendorUserRoleViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    VendorUserRole role;

                    if (request.VendorRoleId != Guid.Empty)//Update
                    {
                        role = db.VendorUserRole.FirstOrDefault(p => p.VendorRoleId == request.VendorRoleId);
                        role.UpdatedBy = request.UpdatedBy;
                        role.UpdatedDate = request.UpdatedDate;
                        db.Entry(role).State = EntityState.Modified;
                    }
                    else//Insert
                    {
                        role = new VendorUserRole
                        {
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            Status = (int)StatusEnum.Active
                        };
                        db.VendorUserRole.Add(role);
                    }
                    role.RoleName = request.RoleName;
                    role.Description = request.Description;
                    db.SaveChanges();

                    if (request.VendorRoleId != Guid.Empty)
                    {
                        #region Remove Old Detail Table Entry
                        List<VendorUserRoleDetail> oldVendorUserRoleDetail = db.VendorUserRoleDetail.Where(p => p.VendorUserRoleId == role.VendorRoleId).ToList();
                        if (oldVendorUserRoleDetail != null && oldVendorUserRoleDetail.Count > 0)
                        {
                            db.VendorUserRoleDetail.RemoveRange(oldVendorUserRoleDetail);
                        }
                        #endregion
                    }

                    #region Insert In Detail Table

                    List<VendorUserRoleDetail> roleDetail = request.VendorUserRoleDetailViewModels.Select(p => new VendorUserRoleDetail
                    {
                        Id = Guid.NewGuid(),
                        AccessPrivileges = p.AccessPrivileges,
                        VendorUserRoleId = p.VendorUserRoleId,
                        IsCreate = p.IsCreate,
                        IsDelete = p.IsDelete,
                        IsUpdate = p.IsUpdate,
                        IsRead = p.IsRead
                    }).ToList();
                    db.VendorUserRoleDetail.AddRange(roleDetail);

                    #endregion

                    db.SaveChanges();
                    transaction.Commit();
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Save Role Permission {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"UserRolePermisssionRepo SaveRolePermission - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Save Role Permission {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRolePermisssionRepo SaveRolePermission - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Save Role Permission {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteUserRolePermission(Guid roleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.VendorUserRoleMapping.Count(p => p.VendorRoleId == roleId);
                if (usedCount > 0)
                    message = "Vendor User Roles";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Role because it is already used in {message}.";
                    return response;
                }
                bool isDefaultRole = db.VendorUserRole.FirstOrDefault(p => p.VendorRoleId == roleId).IsDefaultRole;
                if (isDefaultRole)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Role because it is system record.";
                    return response;
                }
                VendorUserRole vendorUserRole = db.VendorUserRole.FirstOrDefault(p => p.VendorRoleId == roleId);
                if (vendorUserRole != null)
                {
                    vendorUserRole.Status = (int)StatusEnum.Deleted;
                    db.Entry(vendorUserRole).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Role {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorUserRolePermisssionRepo DeleteUserRolePermission - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Role {CommonString.DeleteFailedMsg}";

            }
            return response;
        }
    }
}
