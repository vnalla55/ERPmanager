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
    public interface IFleetRepo
    {
        /// <summary>
        /// Get all fleet from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllFleet(SearchRequestModel searchRequest);

        /// <summary>
        /// Get fleet by perticular afe number id from database.
        /// </summary>
        /// <param name="fleetId">The Fleet identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetFleet(long fleetId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="FleetViewModel"/> object.
        /// </returns>
        FleetViewModel Add();

        /// <summary>
        /// Insert or update fleet in database.
        /// </summary>
        /// <param name="request"><see cref="FleetViewModel"/>The Fleet model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveFleet(FleetViewModel request);

        /// <summary>
        /// Delete fleet by perticular fleet id from database.
        /// </summary>
        /// <param name="fleetId">The AFENumber identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteFleet(long fleetId);

        /// <summary>
        /// Check afenumber duplicate exist or not in database
        /// </summary>
        /// <param name="fleetName">The fleetName identifier.</param>
        /// <param name="fleetId">The lease Fleet identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateFleet(string fleetName, long fleetId);

        /// <summary>
        /// Check perticular user with fleet exist.
        /// </summary>
        /// <param name="userId">The customer identifier.</param>
        /// <param name="fleetId">The lease location identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsUserWithFleetAdded(Guid userId, long fleetId);
    }


    public class FleetRepo : IFleetRepo
    {
        private readonly ILogger<FleetRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public FleetRepo(ILogger<FleetRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllFleet(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                FleetViewModelData fleetViewModelData = new FleetViewModelData();
                IQueryable<FleetViewModel> fleetViewModels = (from f in db.Fleet
                                                              join u in db.Employee on f.UserId equals u.ID
                                                              where f.Status != (int)StatusEnum.Deleted
                                                              select new FleetViewModel()
                                                              {
                                                                  FleetId = f.FleetId,
                                                                  FleetName = f.FleetName,
                                                                  UserId = f.UserId,
                                                                  EmployeeName = u.FirstName + ' ' + u.LastName,
                                                                  CreatedBy = f.CreatedBy,
                                                                  CreatedDate = f.CreatedDate,
                                                                  UpdatedBy = f.UpdatedBy,
                                                                  UpdatedDate = f.UpdatedDate,
                                                                  Status = f.Status
                                                              });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    fleetViewModels = fleetViewModels.Where(e => e.FleetName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                fleetViewModels = fleetViewModels.ApplyFiltering(searchRequest.request.Filters);
                fleetViewModelData.Total = fleetViewModels.Count();
                fleetViewModels = fleetViewModels.ApplySorting(searchRequest.request.Sorts);
                fleetViewModels = fleetViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                fleetViewModelData.Data = fleetViewModels.ToList();
                response.Data = fleetViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FleetRepo GetAllFleet - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetFleet(long fleetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                FleetViewModel fleetViewModel = (from f in db.Fleet
                                                 where f.FleetId == fleetId
                                                 // && f.Status != (int)StatusEnum.Deleted
                                                 select new FleetViewModel()
                                                 {
                                                     FleetId = f.FleetId,
                                                     FleetName = f.FleetName,
                                                     UserId = f.UserId,
                                                     CreatedBy = f.CreatedBy,
                                                     CreatedDate = f.CreatedDate,
                                                     UpdatedBy = f.UpdatedBy,
                                                     UpdatedDate = f.UpdatedDate,
                                                     Status = f.Status
                                                 }).FirstOrDefault();
                if (fleetViewModel != null)
                {
                    fleetViewModel.ListOfEmployee = (from m in db.Employee
                                                     //join ur in db.UserRoleMapping on m.ID equals ur.UserId
                                                     //join r in db.Role on ur.RoleId equals r.RoleId
                                                     where m.Status == (int)StatusEnum.Active
                                                     //&& r.RoleName == "Employee"
                                                     select new SelectListItem()
                                                     {
                                                         Text = m.FirstName + ' ' + m.LastName,
                                                         Value = m.ID.ToString(),
                                                     }).ToList();
                    response.Data = fleetViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"FleetRepo GetFleet - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public FleetViewModel Add()
        {
            try
            {
                FleetViewModel fleetViewModel = new FleetViewModel
                {
                    ListOfEmployee = (from m in db.Employee
                                      //join ur in db.UserRoleMapping on m.ID equals ur.UserId
                                      //join r in db.Role on ur.RoleId equals r.RoleId
                                      where m.Status == (int)StatusEnum.Active
                                      //&& r.RoleName == "Employee"
                                      orderby m.FirstName + ' ' + m.LastName
                                      select new SelectListItem()
                                      {
                                          Text = m.FirstName + ' ' + m.LastName,
                                          Value = m.ID.ToString(),
                                      }).ToList()
                };
                return fleetViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FleetRepo Add - {ex }");
                return null;
            }
        }

        public ApiResponseModel SaveFleet(FleetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Fleet fleet;
                if (request.FleetId > 0)//Update
                {
                    fleet = db.Fleet.FirstOrDefault(p => p.FleetId == request.FleetId);
                    fleet.UpdatedBy = request.UpdatedBy;
                    fleet.UpdatedDate = request.UpdatedDate;
                    db.Entry(fleet).State = EntityState.Modified;
                }
                else //Insert
                {
                    fleet = new Fleet
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.Fleet.Add(fleet);
                }
                fleet.FleetName = request.FleetName;
                fleet.UserId = request.UserId;
                db.SaveChanges();
                response.Message = $"Fleet {CommonString.SaveMsg}";
                response.Data = fleet.FleetId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FleetRepo SaveFleet - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateFleet(string fleetName, long fleetId)
        {
            try
            {
                var Isdup = false;
                if (fleetId > 0)
                    Isdup = db.Fleet.Any(p => p.FleetName == fleetName && p.FleetId != fleetId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Fleet.Any(p => p.FleetName == fleetName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FleetRepo IsDuplicateFleet - {ex }");
                return false;
            }
        }

        public ApiResponseModel DeleteFleet(long fleetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Fleet fleet = db.Fleet.FirstOrDefault(p => p.FleetId == fleetId);
                if (fleet != null)
                {
                    fleet.Status = (int)StatusEnum.Deleted;
                    db.Entry(fleet).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Fleet {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"FleetRepo DeleteFleet - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsUserWithFleetAdded(Guid userId, long fleetId)
        {
            try
            {
                bool Isdup = false;
                if (fleetId > 0)
                    Isdup = db.Fleet.Any(p => p.UserId == userId && p.FleetId != fleetId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Fleet.Any(p => p.UserId == userId && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FleetRepo IsUserWithFleetAdded - {ex }");
                return false;
            }
        }

    }
}
