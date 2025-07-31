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

namespace Rogue.API.Repository
{
    public interface IEmployeeTitleRepo
    {
        /// <summary>
        /// Get all employee title from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllEmployeeTitle(SearchRequestModel searchRequest);

        /// <summary>
        /// Delete employee title by perticular employee title id from database.
        /// </summary>
        /// <param name="employeeTitleId">The EmployeeTitle identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteEmployeeTitle(string employeeTitleId);

        /// <summary>
        /// Insert or update employee title in database.
        /// </summary>
        /// <param name="request"><see cref="EmployeeTitleViewModel"/>The EmployeeTitle model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveEmployeeTitle(EmployeeTitleViewModel request, string changesMadeBy);

        /// <summary>
        /// Get employee title by perticular employee title id from database.
        /// </summary>
        /// <param name="employeeTitleId">The EmployeeTitle identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeTitle(string employeeTitleId);

        /// <summary>
        /// Check employee title duplicate exist or not in database
        /// </summary>
        /// <param name="employeeTitleName">The employee title name identifier.</param>
        /// <param name="employeeTitleId">The employee title identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateEmployeeTitle(string employeeTitleName, Guid employeeTitleId);

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class EmployeeTitleRepo : IEmployeeTitleRepo
    {
        private readonly ILogger<EmployeeTitleRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public EmployeeTitleRepo(ILogger<EmployeeTitleRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel DeleteEmployeeTitle(string employeeTitleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeTitle employeeTitle = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId.ToString() == employeeTitleId);
                if (employeeTitle != null)
                {
                    employeeTitle.Status = (int)StatusEnum.Deleted;
                    db.Entry(employeeTitle).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Employee Title {CommonString.DeleteMsg}";
                    response.Data = employeeTitle.EmployeeTitleId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeTitleRepo DeleteEmployeeTitle - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Employee Title {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetAllEmployeeTitle(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                EmployeeTitleViewModelData employeeTitleViewModelData = new EmployeeTitleViewModelData();
                IQueryable<EmployeeTitleViewModel> employeeTitles = (from e in db.EmployeeTitle
                                                                         //join u in db.Users on e.SupervisorId equals u.ID into cc
                                                                         //from supervisor in cc.DefaultIfEmpty()
                                                                     where e.Status != (int)StatusEnum.Deleted
                                                                     orderby e.EmployeeTitleName
                                                                     select new EmployeeTitleViewModel()
                                                                     {
                                                                         EmployeeTitleId = e.EmployeeTitleId,
                                                                         EmployeeTitleName = e.EmployeeTitleName,
                                                                         IsSupervisor = e.IsSupervisor,
                                                                         CreatedBy = e.CreatedBy,
                                                                         CreatedDate = e.CreatedDate,
                                                                         UpdatedBy = e.UpdatedBy,
                                                                         UpdatedDate = e.UpdatedDate,
                                                                         Status = e.Status,
                                                                         ApprovedStatus = e.ApprovedStatus,
                                                                         ApprovedBy = e.ApprovedBy,
                                                                         RejectReason = e.RejectReason ?? ""
                                                                     });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    employeeTitles = employeeTitles.Where(e => e.EmployeeTitleName.Trim().ToLower().Contains(searchRequest.searchText.Trim().ToLower()));
                }
                employeeTitles = employeeTitles.ApplyFiltering(searchRequest.request.Filters);
                employeeTitleViewModelData.Total = employeeTitles.Count();
                employeeTitles = employeeTitles.ApplySorting(searchRequest.request.Sorts);
                employeeTitles = employeeTitles.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                employeeTitleViewModelData.Data = employeeTitles.ToList();
                response.Data = employeeTitleViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeTitleRepo GetAllEmployeeTitle - {ex }");

                return null;
            }
        }

        public ApiResponseModel GetEmployeeTitle(string employeeTitleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeTitleViewModel employeeTitleViewModel = (from e in db.EmployeeTitle
                                                                 where e.EmployeeTitleId.ToString() == employeeTitleId
                                                                 select new EmployeeTitleViewModel()
                                                                 {
                                                                     EmployeeTitleId = e.EmployeeTitleId,
                                                                     EmployeeTitleName = e.EmployeeTitleName,
                                                                     IsSupervisor = e.IsSupervisor,
                                                                     CreatedBy = e.CreatedBy,
                                                                     CreatedDate = e.CreatedDate,
                                                                     UpdatedBy = e.UpdatedBy,
                                                                     UpdatedDate = e.UpdatedDate,
                                                                     Status = e.Status,
                                                                     ApprovedStatus = e.ApprovedStatus,
                                                                     ApprovedBy = e.ApprovedBy,
                                                                     RejectReason = e.RejectReason ?? ""
                                                                 }).FirstOrDefault();

                if (db.ItemCode.Any(c => c.ItemName == employeeTitleViewModel.EmployeeTitleName && c.Status != (int)StatusEnum.Deleted))
                {
                    employeeTitleViewModel.IsItem = true;
                    employeeTitleViewModel.ItemCodeId = db.ItemCode.Where(c => c.ItemName == employeeTitleViewModel.EmployeeTitleName && c.Status != (int)StatusEnum.Deleted).Select(c => c.ItemCodeId).FirstOrDefault();
                }
                else
                {
                    employeeTitleViewModel.IsItem = false;
                }

                if (employeeTitleViewModel != null)
                {
                    response.Data = employeeTitleViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeTitleRepo GetEmployeeTitle - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveEmployeeTitle(EmployeeTitleViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeTitle employeeTitle;
                if (request.EmployeeTitleId != Guid.Empty)//Update
                {
                    employeeTitle = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == request.EmployeeTitleId);
                    employeeTitle.UpdatedBy = request.UpdatedBy;
                    employeeTitle.UpdatedDate = request.UpdatedDate;
                    db.Entry(employeeTitle).State = EntityState.Modified;
                }
                else //Insert
                {
                    employeeTitle = new EmployeeTitle
                    {
                        EmployeeTitleId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.EmployeeTitle.Add(employeeTitle);
                }
                employeeTitle.EmployeeTitleName = request.EmployeeTitleName;
                employeeTitle.IsSupervisor = request.IsSupervisor;
                employeeTitle.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                db.SaveChanges();
                response.Message = $"Employee Title {CommonString.SaveMsg}";
                response.Data = employeeTitle.EmployeeTitleId;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.EmployeeTitleApproval, employeeTitle.EmployeeTitleId.ToString(), request.EmployeeTitleId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.EmployeeTitleId == Guid.Empty ? false : true);

            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeTitleRepo SaveEmployeeTitle - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public bool IsDuplicateEmployeeTitle(string employeeTitleName, Guid employeeTitleId)
        {
            try
            {
                bool Isdup = false;
                if (employeeTitleId != Guid.Empty)
                    Isdup = db.EmployeeTitle.Any(p => p.EmployeeTitleName == employeeTitleName && p.EmployeeTitleId != employeeTitleId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.EmployeeTitle.Any(p => p.EmployeeTitleName == employeeTitleName && p.Status != (int)StatusEnum.Deleted);

                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeTitleRepo IsDuplicateEmployeeTitle - {ex }");
                return false;
            }
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.EmployeeTitle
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
                _logger.LogError($"EmployeeTitleRepo GetApproveBy - {ex}");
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

                    EmployeeTitle po = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.EmployeeTitleApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.EmployeeTitleName;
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
                _logger.LogError($"EmployeeTitleRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
