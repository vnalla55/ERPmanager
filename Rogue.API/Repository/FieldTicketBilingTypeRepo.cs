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
    public interface IFieldTicketBilingTypeRepo
    {
        /// <summary>
        /// Get all biling type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllFieldTicketBilingType(SearchRequestModel searchRequest);

        /// <summary>
        /// Get biling type by perticular biling type id from database.
        /// </summary>
        /// <param name="bilingTypeId">The BilingType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetFieldTicketBilingType(string bilingTypeId);

        /// <summary>
        /// Insert or update biling type in database.
        /// </summary>
        /// <param name="request"><see cref="FieldTicketBilingTypeViewModel"/>The FieldTicketBilingType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveFieldTicketBilingType(FieldTicketBilingTypeViewModel request);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="FieldTicketBilingTypeViewModel"/> object.
        /// </returns>
        FieldTicketBilingTypeViewModel Add();

        /// <summary>
        /// Delete biling type by perticular afe number id from database.
        /// </summary>
        /// <param name="bilingTypeId">The BilingType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteFieldTicketBilingType(string bilingTypeId);
        ApiResponseModel AllDelete(List<Guid> ids);

        /// <summary>
        /// Check biling type duplicate exist or not in database
        /// </summary>
        /// <param name="bilingTypeName">The billing type identifier.</param>
        /// <param name="bilingTypeId">The biling type identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateFieldTicketBilingType(string bilingTypeName, Guid bilingTypeId);

        /// <summary>
        /// This is use for grid column billing type name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BillingTypeNameFilter();

        /// <summary>
        /// This is use for grid column billing type code name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BillingTypeCodeNameFilter();

    }

    public class FieldTicketBilingTypeRepo : IFieldTicketBilingTypeRepo
    {
        private readonly ILogger<FieldTicketBilingTypeRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public FieldTicketBilingTypeRepo(ILogger<FieldTicketBilingTypeRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetAllFieldTicketBilingType(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                FieldTicketBilingTypeViewModelData fieldTicketBilingTypeViewModelData = new FieldTicketBilingTypeViewModelData();
                IQueryable<FieldTicketBilingTypeViewModel> fieldTicketBilingTypeViewModels = (from e in db.FieldTicketBilingType
                                                                                              where e.Status != (int)StatusEnum.Deleted
                                                                                              orderby e.BilingTypeName ascending
                                                                                              select new FieldTicketBilingTypeViewModel()
                                                                                              {
                                                                                                  BilingTypeId = e.BilingTypeId,
                                                                                                  BilingTypeName = e.BilingTypeName.Trim(),
                                                                                                  CodeName = e.CodeName.Trim(),
                                                                                                  Note = e.Note,
                                                                                                  CreatedBy = e.CreatedBy,
                                                                                                  CreatedDate = e.CreatedDate,
                                                                                                  UpdatedBy = e.UpdatedBy,
                                                                                                  UpdatedDate = e.UpdatedDate,
                                                                                                  Status = e.Status,
                                                                                                  IsSystemRecord = e.IsSystemRecord,
                                                                                                  BranchesName = string.Join(" @,@ ", (from b in db.BranchLocation
                                                                                                                                    join blm in db.BilingTypeBranchMapping on b.BranchId equals blm.BranchId
                                                                                                                                    where blm.BilingTypeId == e.BilingTypeId
                                                                                                                                    select b.BranchLocationName))
                                                                                              });

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    fieldTicketBilingTypeViewModels = fieldTicketBilingTypeViewModels.Where(e => e.BilingTypeName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                      (e.CodeName != null && e.CodeName.ToLower().Contains(searchRequest.searchText.ToLower())));
                }
                fieldTicketBilingTypeViewModels = fieldTicketBilingTypeViewModels.ApplyFiltering(searchRequest.request.Filters);
                fieldTicketBilingTypeViewModelData.Total = fieldTicketBilingTypeViewModels.Count();
                fieldTicketBilingTypeViewModels = fieldTicketBilingTypeViewModels.ApplySorting(searchRequest.request.Sorts);
                fieldTicketBilingTypeViewModels = fieldTicketBilingTypeViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                fieldTicketBilingTypeViewModelData.Data = fieldTicketBilingTypeViewModels.ToList();
                response.Data = fieldTicketBilingTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBilingTypeRepo GetAllFieldTicketBilingType - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetFieldTicketBilingType(string bilingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                FieldTicketBilingTypeViewModel fieldTicketBilingTypeViewModel = (from e in db.FieldTicketBilingType
                                                                                 where e.Status != (int)StatusEnum.Deleted && e.BilingTypeId.ToString() == bilingTypeId
                                                                                 select new FieldTicketBilingTypeViewModel()
                                                                                 {
                                                                                     BilingTypeId = e.BilingTypeId,
                                                                                     BilingTypeName = e.BilingTypeName,
                                                                                     CodeName = e.CodeName,
                                                                                     Note = e.Note,
                                                                                     CreatedBy = e.CreatedBy,
                                                                                     CreatedDate = e.CreatedDate,
                                                                                     UpdatedBy = e.UpdatedBy,
                                                                                     UpdatedDate = e.UpdatedDate,
                                                                                     Status = e.Status,
                                                                                     IsSystemRecord = e.IsSystemRecord
                                                                                 }).FirstOrDefault();
                if (fieldTicketBilingTypeViewModel != null)
                {
                    fieldTicketBilingTypeViewModel.BranchsIds = (from am in db.BilingTypeBranchMapping
                                                                 where am.BilingTypeId == fieldTicketBilingTypeViewModel.BilingTypeId
                                                                 select am.BranchId).ToList();

                    fieldTicketBilingTypeViewModel.ListOfBranchs = (from r in db.BranchLocation
                                                                    where r.Status == (int)StatusEnum.Active
                                                                    orderby r.BranchLocationName ascending
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = r.BranchLocationName,
                                                                        Value = r.BranchId.ToString(),
                                                                    }).ToList();
                    foreach (long selectedValue in fieldTicketBilingTypeViewModel.BranchsIds)
                    {
                        foreach (SelectListItem item in fieldTicketBilingTypeViewModel.ListOfBranchs)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    fieldTicketBilingTypeViewModel.ListOfGLCodeIncome = (from title in db.EquipmentGLCode
                                                                         join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                                                         from atm in aa.DefaultIfEmpty()
                                                                         where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Income
                                                                         && title.Status == (int)StatusEnum.Active
                                                                         orderby title.GLCode ascending
                                                                         select new GlCodeSelectListItem()
                                                                         {
                                                                             GLCode = title.GLCode + " - " + title.GLName,
                                                                             Id = title.EquipmentGLCodeId,
                                                                             ParentId = title.ParentGLCodeId,
                                                                             AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                                                         }).ToList();
                    fieldTicketBilingTypeViewModel.GLCodeIdIncomeIds = (from am in db.BillingTypeGlCodeMapping
                                                                        where am.BillingTypeId == fieldTicketBilingTypeViewModel.BilingTypeId
                                                                        select am.GLCodeId).ToList();

                    response.Data = fieldTicketBilingTypeViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBilingTypeRepo GetFieldTicketBilingType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public FieldTicketBilingTypeViewModel Add()
        {
            try
            {
                FieldTicketBilingTypeViewModel fieldTicketBilingType = new FieldTicketBilingTypeViewModel
                {
                    ListOfBranchs = (from r in db.BranchLocation
                                     where r.Status == (int)StatusEnum.Active
                                     orderby r.BranchLocationName ascending
                                     select new SelectListItem()
                                     {
                                         Text = r.BranchLocationName,
                                         Value = r.BranchId.ToString(),
                                     }).ToList(),
                    ListOfGLCodeIncome = (from title in db.EquipmentGLCode
                                          join a in db.AccountTypeMaster on title.AccountTypeId equals a.AccountTypeId into aa
                                          from atm in aa.DefaultIfEmpty()
                                          where atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Income
                                          && title.Status == (int)StatusEnum.Active
                                          orderby title.GLCode ascending
                                          select new GlCodeSelectListItem()
                                          {
                                              GLCode = title.GLCode + " - " + title.GLName,
                                              Id = title.EquipmentGLCodeId,
                                              ParentId = title.ParentGLCodeId,
                                              AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(atm.IncomeTypeOrExpenseType)
                                          }).ToList()
                };
                return fieldTicketBilingType;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBilingTypeRepo Add - {ex}");
                return null;
            }
        }
        public ApiResponseModel SaveFieldTicketBilingType(FieldTicketBilingTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                FieldTicketBilingType fieldTicketBilingType;
                if (request.BilingTypeId != Guid.Empty)//Update
                {
                    fieldTicketBilingType = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId == request.BilingTypeId);
                    fieldTicketBilingType.UpdatedBy = request.UpdatedBy;
                    fieldTicketBilingType.UpdatedDate = request.UpdatedDate;
                    db.Entry(fieldTicketBilingType).State = EntityState.Modified;

                    #region Delete & Insert  BilingTypeBranchMapping

                    List<BilingTypeBranchMapping> oldBilingTypeBranchMappingList = db.BilingTypeBranchMapping.Where(p => p.BilingTypeId == request.BilingTypeId).ToList();
                    if (oldBilingTypeBranchMappingList != null && oldBilingTypeBranchMappingList.Count > 0)
                    {
                        db.BilingTypeBranchMapping.RemoveRange(oldBilingTypeBranchMappingList);
                    }
                    if (request.BranchsIds != null)
                    {
                        List<BilingTypeBranchMapping> bilingTypeBranchMappings = request.BranchsIds.Select(p => new BilingTypeBranchMapping
                        {
                            BilingTypeId = request.BilingTypeId,
                            BranchId = p,
                        }).ToList();
                        if (bilingTypeBranchMappings != null && bilingTypeBranchMappings.Count > 0)
                        {
                            db.BilingTypeBranchMapping.AddRange(bilingTypeBranchMappings);
                        }
                    }
                    #endregion


                    #region Delete & Insert  BilingTypeBranchMapping

                    List<BillingTypeGlCodeMapping> oldBillingTypeGlCodeMappingList = db.BillingTypeGlCodeMapping.Where(p => p.BillingTypeId == request.BilingTypeId).ToList();
                    if (oldBillingTypeGlCodeMappingList != null && oldBillingTypeGlCodeMappingList.Count > 0)
                    {
                        db.BillingTypeGlCodeMapping.RemoveRange(oldBillingTypeGlCodeMappingList);
                    }
                    if (request.GLCodeIdIncomeIds != null)
                    {
                        List<BillingTypeGlCodeMapping> bilingTypeGlCodeMappings = request.GLCodeIdIncomeIds.Select(p => new BillingTypeGlCodeMapping
                        {
                            Id = Guid.NewGuid(),
                            BillingTypeId = request.BilingTypeId,
                            GLCodeId = p,
                        }).ToList();
                        if (bilingTypeGlCodeMappings != null && bilingTypeGlCodeMappings.Count > 0)
                        {
                            db.BillingTypeGlCodeMapping.AddRange(bilingTypeGlCodeMappings);
                        }
                    }
                    #endregion
                }
                else //Insert
                {
                    fieldTicketBilingType = new FieldTicketBilingType
                    {
                        BilingTypeId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.FieldTicketBilingType.Add(fieldTicketBilingType);
                }
                fieldTicketBilingType.BilingTypeName = request.BilingTypeName;
                fieldTicketBilingType.CodeName = request.CodeName;
                fieldTicketBilingType.Note = request.Note;
                fieldTicketBilingType.IsSystemRecord = request.IsSystemRecord;
                db.SaveChanges();
                if (request.BilingTypeId == Guid.Empty)
                {
                    #region Insert In  BranchLocationCustomerMapping
                    if (request.BranchsIds != null)
                    {
                        List<BilingTypeBranchMapping> bilingTypeBranchMappings = request.BranchsIds.Select(p => new BilingTypeBranchMapping
                        {
                            BilingTypeId = fieldTicketBilingType.BilingTypeId,
                            BranchId = p
                        }).ToList();
                        if (bilingTypeBranchMappings != null && bilingTypeBranchMappings.Count > 0)
                        {
                            db.BilingTypeBranchMapping.AddRange(bilingTypeBranchMappings);
                        }
                    }
                    if (request.GLCodeIdIncomeIds != null)
                    {
                        List<BillingTypeGlCodeMapping> bilingTypeGlCodeMappings = request.GLCodeIdIncomeIds.Select(p => new BillingTypeGlCodeMapping
                        {
                            Id = Guid.NewGuid(),
                            BillingTypeId = fieldTicketBilingType.BilingTypeId,
                            GLCodeId = p,
                        }).ToList();
                        if (bilingTypeGlCodeMappings != null && bilingTypeGlCodeMappings.Count > 0)
                        {
                            db.BillingTypeGlCodeMapping.AddRange(bilingTypeGlCodeMappings);
                        }
                    }

                    db.SaveChanges();
                    #endregion
                }
                response.Message = $"Ticket Biling Type {CommonString.SaveMsg}";
                response.Data = fieldTicketBilingType.BilingTypeId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBilingTypeRepo SaveFieldTicketBilingType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel DeleteFieldTicketBilingType(string bilingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.JobTicket.Count(p => p.BillingTypeId.ToString() == bilingTypeId);
                if (usedCount > 0)
                    message = "Job Ticket";
                else if (usedCount <= 0)
                {
                    usedCount = db.LeaseLocationsAFEHistory.Count(p => p.BillingTypeId.ToString() == bilingTypeId);
                    message = "Lease Locations AFE History";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not Ticket Biling Type because it is already used in {message}.";
                    return response;
                }
                FieldTicketBilingType equipmentGLCode = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId.ToString() == bilingTypeId);
                if (equipmentGLCode != null)
                {
                    equipmentGLCode.Status = (int)StatusEnum.Deleted;
                    db.Entry(equipmentGLCode).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Ticket Biling Type Name {CommonString.DeleteMsg}";
                    response.Data = equipmentGLCode.BilingTypeId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBilingTypeRepo DeleteFieldTicketBilingType - {ex}");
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
                    string bilingTypeId = item.ToString();

                    int usedCount = 0;
                    string message = "";
                    usedCount = db.JobTicket.Count(p => p.BillingTypeId.ToString() == bilingTypeId);
                    if (usedCount > 0)
                        message = "Job Ticket";
                    else if (usedCount <= 0)
                    {
                        usedCount = db.LeaseLocationsAFEHistory.Count(p => p.BillingTypeId.ToString() == bilingTypeId);
                        message = "Lease Locations AFE History";
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not Ticket Biling Type because it is already used in {message}.";
                        return response;
                    }
                    FieldTicketBilingType equipmentGLCode = db.FieldTicketBilingType.FirstOrDefault(p => p.BilingTypeId.ToString() == bilingTypeId);
                    if (equipmentGLCode != null)
                    {
                        equipmentGLCode.Status = (int)StatusEnum.Deleted;
                        db.Entry(equipmentGLCode).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Data = equipmentGLCode.BilingTypeId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"Ticket Biling Type Name {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBilingTypeRepo DeleteFieldTicketBilingType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateFieldTicketBilingType(string bilingTypeName, Guid bilingTypeId)
        {
            try
            {
                bool Isdup = false;
                if (bilingTypeId != Guid.Empty)
                    Isdup = db.FieldTicketBilingType.Any(p => p.BilingTypeName == bilingTypeName && p.BilingTypeId != bilingTypeId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.FieldTicketBilingType.Any(p => p.BilingTypeName == bilingTypeName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBilingTypeRepo IsDuplicateFieldTicketBilingType - {ex}");
                return false;
            }
        }

        public ApiResponseModel BillingTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.FieldTicketBilingType
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby e.BilingTypeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = e.BilingTypeName.Trim(),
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
                    response.Message = " BillingTypeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBilingTypeRepo BillingTypeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BillingTypeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel BillingTypeCodeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.FieldTicketBilingType
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby e.CodeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = e.CodeName.Trim(),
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
                    response.Message = " BillingTypeCodeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBilingTypeRepo BillingTypeCodeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BillingTypeCodeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
