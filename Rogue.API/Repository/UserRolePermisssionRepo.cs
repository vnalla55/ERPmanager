using Microsoft.AspNetCore.Mvc.Rendering;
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
    public interface IUserRolePermisssionRepo
    {
        /// <summary>
        /// Get all user role permission from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllUserRolePermission(SearchRequestModel searchRequest);

        /// <summary>
        /// Get user role permission by perticular account detail type id from database.
        /// </summary>
        /// <param name="roleId">The Role identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUserRolePermisssion(long roleId);

        /// <summary>
        /// Insert or update user role permission in database.
        /// </summary>
        /// <param name="request"> <see cref="RoleModel"/>The RoleModel model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveRolePermission(RoleModel request, string changesMadeBy);

        /// <summary>
        /// Delete user role permission by perticular role id from database.
        /// </summary>
        /// <param name="roleId">The Role identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteUserRolePermission(long roleId);

        /// <summary>
        /// Check user role name duplicate exist or not in database
        /// </summary>
        /// <param name="roleName">The role name identifier.</param>
        /// <param name="roleId">The Role identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateRole(string roleName, long roleId);

        /// <summary>
        /// Get menu & child menu list 
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// Get role name list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetRoleFilter();

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class UserRolePermisssionRepo : IUserRolePermisssionRepo
    {
        private readonly ILogger<IUserRolePermisssionRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public UserRolePermisssionRepo(ILogger<IUserRolePermisssionRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetAllUserRolePermission(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                RoleModelData roleModelData = new RoleModelData();
                IQueryable<RoleModel> rolemodels = (from r in db.Role
                                                    where r.Status != (int)StatusEnum.Deleted
                                                    orderby r.RoleName
                                                    select new RoleModel()
                                                    {
                                                        RoleId = r.RoleId,
                                                        RoleName = r.RoleName,
                                                        Description = r.Description,
                                                        CreatedBy = r.CreatedBy,
                                                        CreatedDate = r.CreatedDate,
                                                        UpdatedBy = r.UpdatedBy,
                                                        UpdatedDate = r.UpdatedDate,
                                                        Status = r.Status,
                                                        IsSystemRecord = r.IsSystemRecord,
                                                        ApprovedStatus = r.ApprovedStatus,
                                                        ApprovedBy = r.ApprovedBy,
                                                        RejectReason = r.RejectReason ?? ""
                                                    });

                if (!string.IsNullOrEmpty(searchRequest.searchText) || searchRequest.roleId != 0)
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    if (searchRequest.roleId != 0)
                    {
                        List<RoleModel> rolemodelslist = rolemodels.ToList();
                        rolemodelslist = rolemodelslist.Where(l => l.RoleId == searchRequest.roleId).ToList();

                        rolemodels = rolemodelslist.AsQueryable<RoleModel>().Where(l => l.RoleName.ToLower().Contains(searchRequest.searchText.ToLower()) || (l.Description != null && l.Description.Contains(searchRequest.searchText.ToLower())));
                    }
                    else
                    {
                        rolemodels = rolemodels.Where(l => l.RoleName.ToLower().Contains(searchRequest.searchText.ToLower()) || (l.Description != null && l.Description.Contains(searchRequest.searchText.ToLower())));
                    }
                }
                rolemodels = rolemodels.ApplyFiltering(searchRequest.request.Filters);
                roleModelData.Total = rolemodels.Count();
                rolemodels = rolemodels.ApplySorting(searchRequest.request.Sorts);
                rolemodels = rolemodels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                roleModelData.Data = rolemodels.ToList();
                response.Data = roleModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRolePermisssionRepo GetAllUserRolePermission - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetUserRolePermisssion(long roleId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                RoleModel roleModel = (from u in db.Role
                                       where u.RoleId == roleId && u.Status != (int)StatusEnum.Deleted
                                       select new RoleModel()
                                       {
                                           RoleId = u.RoleId,
                                           RoleName = u.RoleName,
                                           Description = u.Description,
                                           CreatedBy = u.CreatedBy,
                                           CreatedDate = u.CreatedDate,
                                           UpdatedBy = u.UpdatedBy,
                                           UpdatedDate = u.UpdatedDate,
                                           IsSystemRecord = u.IsSystemRecord,
                                           ApprovedStatus = u.ApprovedStatus,
                                           ApprovedBy = u.ApprovedBy,
                                           RejectReason = u.RejectReason ?? ""
                                       }).FirstOrDefault();
                if (roleModel != null)
                {
                    var menuitem = (from mi in db.MenuItem
                                    where mi.Status == (int)StatusEnum.Active && mi.ParentID == null
                                    orderby mi.SortOrder ascending
                                    select new RolePermissionViewModel
                                    {
                                        MenuItemId = mi.MenuItemId,
                                        MenuItemName = mi.MenuItemName,
                                        ChildMenuList = (from cm in db.MenuItem
                                                         where mi.Status == (int)StatusEnum.Active && cm.ParentID == mi.MenuItemId
                                                         orderby cm.SortOrder ascending
                                                         select new ChildMenuModel
                                                         {
                                                             MenuItemId = cm.MenuItemId,
                                                             MenuItemName = cm.MenuItemName,
                                                             ParentID = cm.ParentID,
                                                             MenuItemActionList = (from mia in db.MenuItemAction
                                                                                   where mia.Status == (int)StatusEnum.Active && mia.MenuItemId == cm.MenuItemId
                                                                                   select new MenuItemActionModel
                                                                                   {
                                                                                       MenuItemId = cm.MenuItemId,
                                                                                       ParentID = cm.ParentID,
                                                                                       MenuItemActionId = mia.MenuItemActionId,
                                                                                       ActionName = mia.ActionName,
                                                                                   }).ToList()
                                                         }).ToList()
                                    }).ToList();

                    List<RolePermissionDataModel> rolepermlist = new List<RolePermissionDataModel>();

                    rolepermlist = (from rd in db.RolePermission
                                    where rd.RoleId == roleModel.RoleId
                                    select new RolePermissionDataModel()
                                    {
                                        RolePermissionId = rd.RolePermissionId,
                                        MenuItemId = rd.MenuItemId,
                                        MenuItemActionId = rd.MenuItemActionId,
                                        IsAccess = rd.IsAccess
                                    }).ToList();

                    foreach (var item in menuitem)
                    {
                        foreach (var per in item.ChildMenuList)
                        {
                            var permission = rolepermlist.Where(x => x.MenuItemId == per.MenuItemId).ToList();

                            foreach (var cmenu in per.MenuItemActionList)
                            {
                                cmenu.IsChecked = permission.Any(x => x.MenuItemActionId == cmenu.MenuItemActionId && x.IsAccess == true);
                            }
                        }
                    }

                    roleModel.RolePermissionViewModel = menuitem;


                    response.Data = roleModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRolePermisssionRepo GetUserRolePermisssion - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveRolePermission(RoleModel request, string changesMadeBy)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    List<RolePermissionViewModel> roleDetailModels = new List<RolePermissionViewModel>();
                    Role role;

                    if (request.RoleId > 0)//Update
                    {
                        role = db.Role.FirstOrDefault(p => p.RoleId == request.RoleId);
                        db.Entry(role).State = EntityState.Modified;

                        #region Delete Role Detail 

                        IQueryable<RolePermission> oldRoleDetailslist = db.RolePermission.Where(p => p.RoleId == request.RoleId);

                        //List<long> newDetailsIds = request.RolePermissionViewModel.Select(p => p.RolePermissionId).ToList();
                        //List<RolePermission> deleteroledetaillist = oldRoleDetailslist.Where(p => !newDetailsIds.Any(u => u == p.RoleId)).ToList();

                        if (oldRoleDetailslist != null && oldRoleDetailslist.ToList().Count > 0)
                        {
                            db.RolePermission.RemoveRange(oldRoleDetailslist);
                            db.SaveChanges();
                        }

                        #endregion

                        #region Save Role Detail

                        foreach (RolePermissionViewModel item in request.RolePermissionViewModel)
                        {
                            foreach (var child in item.ChildMenuList)
                            {
                                foreach (var menuitem in child.MenuItemActionList.Where(x => x.IsChecked == true).ToList())
                                {
                                    RolePermission roleDetail = new RolePermission
                                    {
                                        RoleId = role.RoleId,
                                        MenuItemId = child.MenuItemId,
                                        MenuItemActionId = menuitem.MenuItemActionId,
                                        IsAccess = menuitem.IsChecked,
                                        Status = request.Status,
                                        UpdatedDate = request.UpdatedDate,
                                        UpdatedBy = request.UpdatedBy
                                    };
                                    db.RolePermission.Add(roleDetail);

                                    db.SaveChanges();

                                }
                            }

                        }

                        #endregion
                    }
                    else//Insert
                    {
                        role = new Role
                        {
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            IsSystemRecord = false // New  Role add is not system record.

                        };
                        db.Role.Add(role);
                    }
                    role.RoleName = request.RoleName;
                    role.Description = request.Description;
                    role.UpdatedBy = request.UpdatedBy;
                    role.UpdatedDate = request.UpdatedDate;
                    if (request.Status == 1)
                        role.Status = (int)StatusEnum.Active;
                    else
                        role.Status = (int)StatusEnum.InActive;

                    role.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    db.SaveChanges();
                    if (request.RoleId <= 0)
                    {
                        foreach (RolePermissionViewModel item in request.RolePermissionViewModel)
                        {
                            foreach (var child in item.ChildMenuList)
                            {
                                foreach (var menuitem in child.MenuItemActionList.Where(x => x.IsChecked == true).ToList())
                                {
                                    RolePermission roleDetail = new RolePermission
                                    {
                                        RoleId = role.RoleId,
                                        MenuItemId = child.MenuItemId,
                                        MenuItemActionId = menuitem.MenuItemActionId,
                                        IsAccess = menuitem.IsChecked,
                                        Status = 1,
                                        UpdatedBy = request.CreatedBy,
                                        UpdatedDate = request.CreatedDate
                                    };
                                    db.RolePermission.Add(roleDetail);
                                    db.SaveChanges();
                                }
                            }

                        }
                    }
                    response.Message = $"Role & Permission {CommonString.SaveMsg}";
                    response.Data = role.RoleId;
                    transaction.Commit();

                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.UserRolePermissionApproval, role.RoleId.ToString(), request.RoleId != 0 ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.RoleId == 0 ? false : true);

                }
                catch (Exception ex)
                {
                    _logger.LogError($"UserRolePermisssionRepo SaveRolePermission - {ex }");
                    transaction.Rollback();
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRolePermisssionRepo SaveRolePermission - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateRole(string roleName, long roleId)
        {
            using var db = _tenantDbContextFactory.Create();
            try
            {
                bool Isdup = false;
                if (roleId > 0)
                    Isdup = db.Role.Any(p => p.RoleName == roleName && p.RoleId != roleId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Role.Any(p => p.RoleName == roleName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRolePermisssionRepo IsDuplicateRole - {ex }");
                return false;
            }
        }

        public ApiResponseModel DeleteUserRolePermission(long roleId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Role role = db.Role.FirstOrDefault(p => p.RoleId == roleId);

                if (role.IsSystemRecord == false)
                {
                    List<RolePermission> roleperm = db.RolePermission.Where(r => r.RoleId == roleId).ToList();

                    if (roleperm != null)
                    {
                        db.RolePermission.RemoveRange(roleperm);
                        db.SaveChanges();
                    }

                    if (role != null)
                    {
                        role.Status = (int)StatusEnum.Deleted;
                        db.Entry(role).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Message = $"User Role Permission {CommonString.DeleteMsg}";
                        response.Data = role.RoleId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = CommonString.SystemRecord;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRolePermisssionRepo DeleteUserRolePermission - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public ApiResponseModel Add()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                RoleModel menuItemViewModel = new RoleModel();

                menuItemViewModel.RolePermissionViewModel = (from mi in db.MenuItem
                                                             where mi.Status == (int)StatusEnum.Active && mi.ParentID == null
                                                             orderby mi.SortOrder ascending
                                                             select new RolePermissionViewModel
                                                             {
                                                                 MenuItemId = mi.MenuItemId,
                                                                 MenuItemName = mi.MenuItemName,
                                                                 ParentID = mi.ParentID,
                                                                 ChildMenuList = (from cm in db.MenuItem
                                                                                  where cm.Status == (int)StatusEnum.Active && cm.ParentID == mi.MenuItemId
                                                                                  select new ChildMenuModel
                                                                                  {
                                                                                      MenuItemId = cm.MenuItemId,
                                                                                      MenuItemName = cm.MenuItemName,
                                                                                      ParentID = cm.ParentID,
                                                                                      MenuItemActionList = (from mia in db.MenuItemAction
                                                                                                            where mia.Status == (int)StatusEnum.Active && mia.MenuItemId == cm.MenuItemId
                                                                                                            select new MenuItemActionModel
                                                                                                            {
                                                                                                                MenuItemId = cm.MenuItemId,
                                                                                                                ParentID = cm.ParentID,
                                                                                                                MenuItemActionId = mia.MenuItemActionId,
                                                                                                                ActionName = mia.ActionName,
                                                                                                            }).ToList()
                                                                                  }).ToList()
                                                             }).ToList();


                if (menuItemViewModel.RolePermissionViewModel != null)
                {
                    response.Data = menuItemViewModel;
                    response.Message = "Add Success.";
                }
                else
                {
                    response.Data = new RoleModel();
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRolePermisssionRepo Add - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Add failed.";
            }
            return response;
        }

        public ApiResponseModel GetRoleFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfRole = (from usr in db.Role
                                                   where usr.Status != (int)StatusEnum.Deleted
                                                   orderby usr.RoleName ascending
                                                   select new SelectListItem()
                                                   {
                                                       Text = usr.RoleName
                                                   }).Distinct().ToList().Where(p => !string.IsNullOrEmpty(p.Text)).ToList();
                if (listOfRole == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfRole;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRolePermisssionRepo GetRoleFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetRoleFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetApproveBy()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.Role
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
                _logger.LogError($"ItemCategoryRepo GetApproveBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ApproveBy failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdsLong)
                {
                    Role po = db.Role.FirstOrDefault(p => p.RoleId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = Guid.Empty;
                    arvm.IdLong = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.UserRolePermissionApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = Guid.Empty;
                    jtmv.Name = po.RoleName;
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
                _logger.LogError($"ItemCategoryRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
