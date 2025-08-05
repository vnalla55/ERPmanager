using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IAssignmentTypeRepo
    {
        /// <summary>
        /// Get all assignmenttype from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAssignmentType(SearchRequestModel searchRequest);

        /// <summary>
        /// Get assignmenttype by perticular assignmenttypeid from database.
        /// </summary>
        /// <param name="assignmentTypeId">The AssignmentType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAssignmentType(Guid assignmentTypeId);

        /// <summary>
        /// Insert or update assignmenttype in database.
        /// </summary>
        /// <param name="request"><see cref="AssignmentTypeViewModel"/>The AssignmentType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAssignmentType(AssignmentTypeViewModel request);

        /// <summary>
        /// Delete assignmenttype by perticular assignmenttypeid from database.
        /// </summary>
        /// <param name="assignmentTypeId">The AssignmentType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteAssignmentType(Guid assignmentTypeId);

        /// <summary>
        /// Check assignment type duplicate exist or not in database
        /// </summary>
        /// <param name="assignmentTypeName">The assignment type name.</param>
        /// <param name="assignmentTypeId">The assignment type identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateAssignmentType(string assignmentTypeName, Guid assignmentTypeId);
    }

    public class AssignmentTypeRepo : IAssignmentTypeRepo
    {
        private readonly ILogger<AssignmentTypeRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public AssignmentTypeRepo(ILogger<AssignmentTypeRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetAllAssignmentType(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                AssignmentTypeViewModelData assignmentTypeViewModelData = new AssignmentTypeViewModelData();
                IQueryable<AssignmentTypeViewModel> assignmentTypeViewModel = (from e in db.AssignmentType
                                                                               where e.Status != (int)StatusEnum.Deleted
                                                                               select new AssignmentTypeViewModel()
                                                                               {
                                                                                   AssignmentTypeId = e.AssignmentTypeId,
                                                                                   AssignmentTypeName = e.AssignmentTypeName,
                                                                                   CreatedBy = e.CreatedBy,
                                                                                   CreatedDate = e.CreatedDate,
                                                                                   UpdatedBy = e.UpdatedBy,
                                                                                   UpdatedDate = e.UpdatedDate,
                                                                                   Status = e.Status
                                                                               });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    assignmentTypeViewModel = assignmentTypeViewModel.Where(e => e.AssignmentTypeName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                assignmentTypeViewModel = assignmentTypeViewModel.ApplyFiltering(searchRequest.request.Filters);
                assignmentTypeViewModelData.Total = assignmentTypeViewModel.Count();
                assignmentTypeViewModel = assignmentTypeViewModel.ApplySorting(searchRequest.request.Sorts);
                assignmentTypeViewModel = assignmentTypeViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                assignmentTypeViewModelData.Data = assignmentTypeViewModel.ToList();
                response.Data = assignmentTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssignmentTypeRepo GetAllAssignmentType - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetAssignmentType(Guid assignmentTypeId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AssignmentTypeViewModel assignmentTypeViewModel = (from a in db.AssignmentType
                                                                   where a.Status != (int)StatusEnum.Deleted
                                                                   && a.AssignmentTypeId == assignmentTypeId
                                                                   select new AssignmentTypeViewModel()
                                                                   {
                                                                       AssignmentTypeId = a.AssignmentTypeId,
                                                                       AssignmentTypeName = a.AssignmentTypeName,
                                                                       CreatedBy = a.CreatedBy,
                                                                       CreatedDate = a.CreatedDate,
                                                                       UpdatedBy = a.UpdatedBy,
                                                                       UpdatedDate = a.UpdatedDate,
                                                                       Status = a.Status
                                                                   }).FirstOrDefault();
                if (assignmentTypeViewModel != null)
                {
                    response.Data = assignmentTypeViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssignmentTypeRepo GetAssignmentType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveAssignmentType(AssignmentTypeViewModel request)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AssignmentType assignmentType;
                if (request.AssignmentTypeId != Guid.Empty)//Update
                {
                    assignmentType = db.AssignmentType.FirstOrDefault(p => p.AssignmentTypeId == request.AssignmentTypeId);
                    assignmentType.UpdatedBy = request.UpdatedBy;
                    assignmentType.UpdatedDate = request.UpdatedDate;
                    db.Entry(assignmentType).State = EntityState.Modified;
                }
                else //Insert
                {
                    assignmentType = new AssignmentType
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.AssignmentType.Add(assignmentType);
                }
                assignmentType.AssignmentTypeName = request.AssignmentTypeName;
                db.SaveChanges();
                response.Data = assignmentType.AssignmentTypeId;
                response.Message = $"Assignment Type {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssignmentTypeRepo SaveAssignmentType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Assignment Type {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public bool IsDuplicateAssignmentType(string assignmentTypeName, Guid assignmentTypeId)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                bool Isdup = false;
                if (assignmentTypeId != Guid.Empty)
                    Isdup = db.AssignmentType.Any(p => p.AssignmentTypeName == assignmentTypeName && p.AssignmentTypeId != assignmentTypeId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.AssignmentType.Any(p => p.AssignmentTypeName == assignmentTypeName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssignmentTypeRepo IsDuplicateAssignmentType - {ex }");
                return false;
            }
        }

        public ApiResponseModel DeleteAssignmentType(Guid assignmentTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using var db = _tenantDbContextFactory.Create();
                int usedCount = 0;
                string message = "";
                usedCount = db.AssignAsset.Count(p => p.IsDeleted == false && p.AssignmentTypeId == assignmentTypeId);
                if (usedCount > 0)
                    message = "Manage Asset";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Assignment Type because it is already used in {message}.";
                    return response;
                }
                AssignmentType assignmentType = db.AssignmentType.FirstOrDefault(p => p.AssignmentTypeId == assignmentTypeId);
                if (assignmentType != null)
                {
                    assignmentType.Status = (int)StatusEnum.Deleted;
                    db.Entry(assignmentType).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Assignment Type {CommonString.DeleteMsg}";
                    response.Data = assignmentType.AssignmentTypeId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssignmentTypeRepo DeleteAssignmentType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
    }
}
