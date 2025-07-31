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
    public interface IDepartmentRepo
    {
        /// <summary>
        /// Get all department from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllDepartment(SearchRequestModel searchRequest);

        /// <summary>
        /// Get department by perticular afe department id from database.
        /// </summary>
        /// <param name="departmentId">The Department identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetDepartment(Guid departmentId);

        /// <summary>
        /// Insert or update department in database.
        /// </summary>
        /// <param name="request"><see cref="DepartmentViewModel"/>The Department model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveDepartment(DepartmentViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete department by perticular department id from database.
        /// </summary>
        /// <param name="departmentId">The Department identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteDepartment(Guid departmentId);

        /// <summary>
        /// Check afenumber duplicate exist or not in database
        /// </summary>
        /// <param name="departmentName">The department name identifier.</param>
        /// <param name="departmentId">The Department identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateDepartment(string departmentName, Guid departmentId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// Get all alternative approver list
        /// </summary>
        /// <param name="branchLocationId">The Branch location identifier.</param>
        /// <returns></returns>
        ApiResponseModel FillAlternateApprover(string branchLocationId);

        /// <summary>
        /// This is use for grid column department name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DepartmentNameFilter();

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly ILogger<DepartmentRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public DepartmentRepo(ILogger<DepartmentRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllDepartment(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                DepartmentViewModelData departmentViewModelData = new DepartmentViewModelData();
                var departmentEntities = (from e in db.Department
                                          join u in db.Employee on e.DepartmentManagerId equals u.ID into user
                                          from ur in user.DefaultIfEmpty()
                                          join us in db.Employee on e.AlternateApproverId equals us.ID into AlternateUser
                                          from usl in AlternateUser.DefaultIfEmpty()
                                          where e.Status != (int)StatusEnum.Deleted
                                          orderby e.DepartmentName ascending
                                          select new
                                          {
                                              e.DepartmentId,
                                              e.DepartmentName,
                                              e.CreatedBy,
                                              e.CreatedDate,
                                              e.UpdatedBy,
                                              e.UpdatedDate,
                                              e.Status,
                                              e.ApprovedStatus,
                                              e.ApprovedBy,
                                              e.RejectReason,
                                              e.BranchLocationIds,
                                              e.DepartmentManagerId,
                                              DepartmentManagerName = ur != null ? ur.FirstName + " " + ur.LastName : "",
                                              AlternateApproverName = usl != null ? usl.FirstName + " " + usl.LastName : ""
                                          }).AsEnumerable(); // Materialize to memory

                IQueryable<DepartmentViewModel> departmentViewModels = departmentEntities
                    .Select(e =>
                    {
                        var branchIds = string.IsNullOrWhiteSpace(e.BranchLocationIds)
                            ? new List<long>()
                            : e.BranchLocationIds
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(id => long.TryParse(id, out var val) ? val : 0)
                                .Where(val => val > 0)
                                .ToList();

                        var branchNames = db.BranchLocation
                            .Where(b => branchIds.Contains(b.BranchId))
                            .Select(b => b.BranchLocationName)
                            .ToList();

                        return new DepartmentViewModel
                        {
                            DepartmentId = e.DepartmentId,
                            DepartmentName = e.DepartmentName,
                            CreatedBy = e.CreatedBy,
                            CreatedDate = e.CreatedDate,
                            UpdatedBy = e.UpdatedBy,
                            UpdatedDate = e.UpdatedDate,
                            Status = e.Status,
                            ApprovedStatus = e.ApprovedStatus,
                            ApprovedBy = e.ApprovedBy,
                            RejectReason = e.RejectReason ?? "",
                            NoOfUsers = db.Employee.Count(p =>
                                p.Status != (int)StatusEnum.Deleted &&
                                ("," + p.DepartmentIds + ",").Contains("," + e.DepartmentId + ",")),
                            DepartmentManager = e.DepartmentManagerName,
                            AlternateApprover = e.AlternateApproverName,
                            Branch = string.Join(", ", branchNames),
                            BranchLocationIds = branchIds
                        };
                    }).AsQueryable();

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    departmentViewModels = departmentViewModels.Where(e => e.DepartmentName.ToLower().Contains(searchRequest.searchText.ToLower()) || e.NoOfUsers.ToString().Contains(searchRequest.searchText));
                }
                departmentViewModels = departmentViewModels.ApplyFiltering(searchRequest.request.Filters);
                departmentViewModelData.Total = departmentViewModels.Count();
                departmentViewModels = departmentViewModels.ApplySorting(searchRequest.request.Sorts);
                departmentViewModels = departmentViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                departmentViewModelData.Data = departmentViewModels.ToList();
                response.Data = departmentViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DepartmentRepo GetAllDepartment - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetDepartment(Guid departmentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //DepartmentViewModel departmentViewModel = (from a in db.Department
                //                                           where a.Status != (int)StatusEnum.Deleted
                //                                           && a.DepartmentId == departmentId
                //                                           select new DepartmentViewModel()
                //                                           {
                //                                               DepartmentId = a.DepartmentId,
                //                                               DepartmentName = a.DepartmentName,
                //                                               DepartmentNumber = a.DepartmentNumber,
                //                                               CreatedBy = a.CreatedBy,
                //                                               CreatedDate = a.CreatedDate,
                //                                               UpdatedBy = a.UpdatedBy,
                //                                               UpdatedDate = a.UpdatedDate,
                //                                               BranchLocationIds = !string.IsNullOrEmpty(a.BranchLocationIds)
                //                                                ? a.BranchLocationIds.Split(',').Select(long.Parse).ToList()
                //                                                : new List<long>(),
                //                                               DepartmentManagerId = a.DepartmentManagerId,
                //                                               AlternateApproverId = a.AlternateApproverId,
                //                                               Status = a.Status,
                //                                               ApprovedStatus = a.ApprovedStatus,
                //                                               ApprovedBy = a.ApprovedBy,
                //                                               RejectReason = a.RejectReason ?? ""
                //                                           }).FirstOrDefault();

                // Fetch the raw entity (not the projected view model)
                var departmentEntity = db.Department
                    .FirstOrDefault(a => a.Status != (int)StatusEnum.Deleted && a.DepartmentId == departmentId);

                DepartmentViewModel departmentViewModel = null;

                if (departmentEntity != null)
                {
                    departmentViewModel = new DepartmentViewModel
                    {
                        DepartmentId = departmentEntity.DepartmentId,
                        DepartmentName = departmentEntity.DepartmentName,
                        DepartmentNumber = departmentEntity.DepartmentNumber,
                        CreatedBy = departmentEntity.CreatedBy,
                        CreatedDate = departmentEntity.CreatedDate,
                        UpdatedBy = departmentEntity.UpdatedBy,
                        UpdatedDate = departmentEntity.UpdatedDate,
                        DepartmentManagerId = departmentEntity.DepartmentManagerId,
                        AlternateApproverId = departmentEntity.AlternateApproverId,
                        Status = departmentEntity.Status,
                        ApprovedStatus = departmentEntity.ApprovedStatus,
                        ApprovedBy = departmentEntity.ApprovedBy,
                        RejectReason = departmentEntity.RejectReason ?? "",
                        BranchLocationIds = string.IsNullOrWhiteSpace(departmentEntity.BranchLocationIds)
                            ? new List<long>()
                            : departmentEntity.BranchLocationIds
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(id => long.TryParse(id, out var val) ? val : 0)
                                .Where(val => val > 0)
                                .ToList()
                    };
                }

                if (departmentViewModel != null)
                {
                    List<UnAssignedDepartmentsUser> UnAssignedDepartmentsUsers = new List<UnAssignedDepartmentsUser>();
                    departmentViewModel.ListOfStatus = (from r in db.Status
                                                        where r.Description != "Deleted"
                                                        orderby r.Description ascending
                                                        select new SelectListItem()
                                                        {
                                                            Text = r.Description,
                                                            Value = r.StatusID.ToString(),
                                                        }).ToList();
                    departmentViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                                where bl.Status == (int)StatusEnum.Active
											                    && bl.BranchId == 4 || bl.BranchId == 32
																orderby bl.BranchLocationName ascending
                                                                select new SelectListItem()
                                                                {
                                                                    Text = bl.BranchLocationName,
                                                                    Value = bl.BranchId.ToString(),
                                                                }).ToList();
                    departmentViewModel.ListOfDepartmentManager = (from usr in db.Employee
                                                                       //where usr.Status == (int)StatusEnum.Active
                                                                   orderby usr.FirstName + ' ' + usr.LastName ascending
                                                                   select new SelectListItem()
                                                                   {
                                                                       Text = usr.FirstName + ' ' + usr.LastName,
                                                                       Value = usr.ID.ToString(),
                                                                       Group = new SelectListGroup
                                                                       {
                                                                           Name = usr.Status == (int)StatusEnum.Active ? "Active" : usr.Status == (int)StatusEnum.InActive ? "InActive" : "Deleted"
                                                                       }
                                                                   }).ToList();
                    departmentViewModel.ListOfAlternateApprover = (from usr in db.Employee
                                                                   where
                                                                       string.Join(",", departmentViewModel.BranchLocationIds) == usr.BranchLocationIds &&
                                                                       usr.ID != departmentEntity.DepartmentManagerId
                                                                   orderby usr.FirstName + " " + usr.LastName ascending
                                                                   select new SelectListItem()
                                                                   {
                                                                       Text = usr.FirstName + " " + usr.LastName,
                                                                       Value = usr.ID.ToString(),
                                                                       Group = new SelectListGroup
                                                                       {
                                                                           Name = usr.Status == (int)StatusEnum.Active ? "Active" :
                                                                                  usr.Status == (int)StatusEnum.InActive ? "InActive" : "Deleted"
                                                                       }
                                                                   }).ToList();
                    List<UnAssignedDepartmentsUser> NotAssignedEmployees = (from usr in db.Employee
                                                                            where usr.Status == (int)StatusEnum.Active
                                                                            && (string.IsNullOrEmpty(usr.DepartmentIds))
                                                                            orderby usr.FirstName + " " + usr.LastName
                                                                            select new UnAssignedDepartmentsUser()
                                                                            {
                                                                                EmployeeId = usr.ID,
                                                                                EmployeeName = usr.FirstName + " " + usr.LastName,
                                                                                IsChecked = false
                                                                            }).ToList();

                    List<UnAssignedDepartmentsUser> CurrentDepartmentEmployee = (from usr in db.Employee
                                                                                 where usr.Status == (int)StatusEnum.Active
                                                                                 && !string.IsNullOrEmpty(usr.DepartmentIds)
                                                                                 && ("," + usr.DepartmentIds + ",").Contains("," + departmentViewModel.DepartmentId + ",")
                                                                                 orderby usr.FirstName + " " + usr.LastName
                                                                                 select new UnAssignedDepartmentsUser()
                                                                                 {
                                                                                     EmployeeId = usr.ID,
                                                                                     EmployeeName = usr.FirstName + " " + usr.LastName,
                                                                                     IsChecked = true
                                                                                 }).ToList();

                    UnAssignedDepartmentsUsers.AddRange(NotAssignedEmployees);
                    UnAssignedDepartmentsUsers.AddRange(CurrentDepartmentEmployee);
                    departmentViewModel.UnAssignedDepartmentsUsers = UnAssignedDepartmentsUsers;
                    response.Message = "GetDepartment Success.";
                    response.Data = departmentViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DepartmentRepo GetDepartment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetDepartment failed.";
            }
            return response;
        }

        public ApiResponseModel SaveDepartment(DepartmentViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    Department department;
                    if (request.DepartmentId != Guid.Empty)//Update
                    {
                        department = db.Department.FirstOrDefault(p => p.DepartmentId == request.DepartmentId);
                        department.UpdatedBy = request.UpdatedBy;
                        department.UpdatedDate = request.UpdatedDate;
                        db.Entry(department).State = EntityState.Modified;
                    }
                    else //Insert
                    {
                        department = new Department
                        {
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate
                        };
                        db.Department.Add(department);
                    }
                    department.DepartmentName = request.DepartmentName;
                    department.DepartmentNumber = request.DepartmentNumber;
                    department.DepartmentManagerId = request.DepartmentManagerId;
                    department.AlternateApproverId = request.AlternateApproverId;
                    department.BranchLocationIds = request.BranchLocationIds != null
                        ? string.Join(",", request.BranchLocationIds)
                        : string.Empty;
                    if (request.Status == 1)
                        department.Status = (int)StatusEnum.Active;
                    else
                        department.Status = (int)StatusEnum.InActive;
                    department.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                    db.SaveChanges();

                    #region UnAssignedDepartmentsUsers - Coomon code for  Save & Update 

                    List<Guid> isCheckedUserIds = request.UnAssignedDepartmentsUsers.Where(p => p.IsChecked).Select(p => p.EmployeeId).ToList();
                    List<Employee> currentDepartmentUsers = db.Employee.Where(p => p.Status != (int)StatusEnum.Deleted && isCheckedUserIds.Any(u => u == p.ID)).ToList();
                    foreach (Employee item in currentDepartmentUsers)
                    {
                        item.DepartmentIds = department.DepartmentId.ToString();
                        db.Entry(item).State = EntityState.Modified;
                    }
                    List<Guid> isNotCheckedUserIds = request.UnAssignedDepartmentsUsers.Where(p => p.IsChecked == false).Select(p => p.EmployeeId).ToList();
                    List<Employee> updateUserDepartmentList = db.Employee.Where(p => p.Status != (int)StatusEnum.Deleted && isNotCheckedUserIds.Any(u => u == p.ID)).ToList();
                    foreach (Employee item in updateUserDepartmentList)
                    {
                        item.DepartmentIds = null;
                        db.Entry(item).State = EntityState.Modified;
                    }
                    db.SaveChanges();

                    #endregion

                    transaction.Commit();
                    response.Message = $"Department {CommonString.SaveMsg}";
                    response.Data = department.DepartmentId;

                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.DepartmentApproval, department.DepartmentId.ToString(), request.DepartmentId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.DepartmentId == Guid.Empty ? false : true);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"DepartmentRepo SaveDepartment - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Department {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DepartmentRepo SaveDepartment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Department {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public bool IsDuplicateDepartment(string departmentName, Guid departmentId)
        {
            try
            {
                bool Isdup = false;
                if (departmentId != Guid.Empty)
                    Isdup = db.Department.Any(p => p.DepartmentName == departmentName && p.DepartmentId != departmentId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Department.Any(p => p.DepartmentName == departmentName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DepartmentRepo IsDuplicateDepartment - {ex}");
                return false;
            }
        }

        public ApiResponseModel DeleteDepartment(Guid departmentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    int usedCount = 0;
                    string message = "";
                    usedCount = db.Employee.Count(p =>
                        p.Status != (int)StatusEnum.Deleted &&
                        !string.IsNullOrEmpty(p.DepartmentIds) &&
                        ("," + p.DepartmentIds + ",").Contains("," + departmentId + ","));
                    if (usedCount > 0)
                        message = "User";
                    else if (usedCount <= 0)
                    {
                        usedCount = db.AssignAsset.Count(p => p.IsDeleted == false && p.DepartmentId == departmentId);
                        message = "Manage Asset";
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        //response.Message = $"Can not delete Department because it is already used in {message}.";
                        response.Message = $"Department cannot be deleted, {message} under this department must be removed first.";
                        return response;
                    }
                    Department department = db.Department.FirstOrDefault(p => p.DepartmentId == departmentId);
                    if (department != null)
                    {
                        #region Update User Departments to null 
                        List<Employee> updateUserDepartmentList = db.Employee
                            .Where(p => p.Status != (int)StatusEnum.Deleted &&
                                        ("," + p.DepartmentIds + ",").Contains("," + department.DepartmentId + ","))
                            .ToList();
                        foreach (Employee item in updateUserDepartmentList)
                        {
                            item.DepartmentIds = null;
                            db.Entry(item).State = EntityState.Modified;
                        }
                        #endregion

                        department.Status = (int)StatusEnum.Deleted;
                        db.Entry(department).State = EntityState.Modified;
                        db.SaveChanges();

                        transaction.Commit();
                        response.Data = department.DepartmentId;
                        response.Message = $"Department {CommonString.DeleteMsg}";
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"DepartmentRepo DeleteDepartment - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Department {CommonString.DeleteFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DepartmentRepo DeleteDepartment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Department {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DepartmentViewModel departmentViewModel = new DepartmentViewModel
                {
                    ListOfStatus = (from r in db.Status
                                    where r.Description != "Deleted"
                                    orderby r.Description ascending
                                    select new SelectListItem()
                                    {
                                        Text = r.Description,
                                        Value = r.StatusID.ToString(),
                                    }).ToList(),
                    ListOfBranchLocation = (from bl in db.BranchLocation
                                            where bl.Status == (int)StatusEnum.Active
                                            && bl.BranchId == 4 || bl.BranchId == 32
                                            orderby bl.BranchLocationName ascending
                                            select new SelectListItem()
                                            {
                                                Text = bl.BranchLocationName,
                                                Value = bl.BranchId.ToString(),
                                            }).ToList(),
                    //ListOfDepartmentManager = (from usr in db.Employee
                    //                               //where usr.Status == (int)StatusEnum.Active
                    //                           orderby usr.FirstName + ' ' + usr.LastName ascending
                    //                           select new SelectListItem()
                    //                           {
                    //                               Text = usr.FirstName + ' ' + usr.LastName,
                    //                               Value = usr.ID.ToString(),
                    //                               Group = new SelectListGroup
                    //                               {
                    //                                   Name = usr.Status == (int)StatusEnum.Active ? "Active" : usr.Status == (int)StatusEnum.InActive ? "InActive" : "Deleted"
                    //                               }
                    //                           }).ToList(),
                    UnAssignedDepartmentsUsers = (from usr in db.Employee
                                                  where usr.Status == (int)StatusEnum.Active
                                                  && (usr.DepartmentIds == null || usr.DepartmentIds == "")
                                                  orderby usr.FirstName + ' ' + usr.LastName
                                                  select new UnAssignedDepartmentsUser()
                                                  {
                                                      EmployeeId = usr.ID,
                                                      EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                      IsChecked = false
                                                  }).ToList()
                };
                if (departmentViewModel != null)
                {
                    response.Message = "Add Success.";
                    response.Data = departmentViewModel;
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
                _logger.LogError($"DepartmentRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Add failed.";
            }
            return response;
        }

        public ApiResponseModel FillAlternateApprover(string branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DepartmentViewModel departmentViewModel = new DepartmentViewModel();
                List<SelectListItem> listOfAlternateApprover = new List<SelectListItem>();
                //departmentViewModel.ListOfAlternateApprover = (from usr in db.Employee
                //                                               where
                //                                               //usr.Status == (int)StatusEnum.Active &&
                //                                                ("," + usr.BranchLocationIds + ",").Contains("," + branchLocationId.ToString() + ",")
                //                                               orderby usr.FirstName + ' ' + usr.LastName ascending
                //                                               select new SelectListItem()
                //                                               {
                //                                                   Text = usr.FirstName + ' ' + usr.LastName,
                //                                                   Value = usr.ID.ToString(),
                //                                                   Group = new SelectListGroup
                //                                                   {
                //                                                       Name = usr.Status == (int)StatusEnum.Active ? "Active" : usr.Status == (int)StatusEnum.InActive ? "InActive" : "Deleted"
                //                                                   }
                //                                               }).ToList();
                departmentViewModel.ListOfDepartmentManager = (from usr in db.Employee
                                                                   //where usr.Status == (int)StatusEnum.Active
                                                               orderby usr.FirstName + ' ' + usr.LastName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = usr.FirstName + ' ' + usr.LastName,
                                                                   Value = usr.ID.ToString(),
                                                                   Group = new SelectListGroup
                                                                   {
                                                                       Name = usr.Status == (int)StatusEnum.Active ? "Active" : usr.Status == (int)StatusEnum.InActive ? "InActive" : "Deleted"
                                                                   }
                                                               }).ToList();
                if (listOfAlternateApprover == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = departmentViewModel;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DepartmentRepo FillAlternateApprover - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillAlternateApprover failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel DepartmentNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.Department
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby e.DepartmentName ascending
                                    select new SelectListItem()
                                    {
                                        Text = e.DepartmentName.Trim(),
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
                    response.Message = " DepartmentNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"DepartmentRepo DepartmentNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DepartmentNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.Department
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
                _logger.LogError($"DepartmentRepo GetApproveBy - {ex}");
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

                    Department po = db.Department.FirstOrDefault(p => p.DepartmentId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.DepartmentApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.DepartmentName;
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
                _logger.LogError($"DepartmentRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
