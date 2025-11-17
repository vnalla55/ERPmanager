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
    public interface IFieldTicketBillingTypeRepo
    {
        /// <summary>
        /// Get all billing type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllFieldTicketBillingType(SearchRequestModel searchRequest);

        /// <summary>
        /// Get billing type by perticular billing type id from database.
        /// </summary>
        /// <param name="billingTypeId">The BillingType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetFieldTicketBillingType(string billingTypeId);

        /// <summary>
        /// Insert or update billing type in database.
        /// </summary>
        /// <param name="request"><see cref="FieldTicketBillingTypeViewModel"/>The FieldTicketBillingType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveFieldTicketBillingType(FieldTicketBillingTypeViewModel request);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="FieldTicketBillingTypeViewModel"/> object.
        /// </returns>
        FieldTicketBillingTypeViewModel Add();

        /// <summary>
        /// Delete billing type by perticular afe number id from database.
        /// </summary>
        /// <param name="billingTypeId">The BillingType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteFieldTicketBillingType(string billingTypeId);
        ApiResponseModel AllDelete(List<Guid> ids);

        /// <summary>
        /// Check billing type duplicate exist or not in database
        /// </summary>
        /// <param name="billingTypeName">The billing type identifier.</param>
        /// <param name="billingTypeId">The billing type identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateFieldTicketBillingType(string billingTypeName, Guid billingTypeId);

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

    public class FieldTicketBillingTypeRepo : IFieldTicketBillingTypeRepo
    {
        private readonly ILogger<FieldTicketBillingTypeRepo> _logger;
        public RogueDbContext db;

        public FieldTicketBillingTypeRepo(ILogger<FieldTicketBillingTypeRepo> logger, RogueDbContext _db)
        {
            _logger = logger;
            db = _db;
        }

        public ApiResponseModel GetAllFieldTicketBillingType(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                FieldTicketBillingTypeViewModelData fieldTicketBillingTypeViewModelData = new FieldTicketBillingTypeViewModelData();
                IQueryable<FieldTicketBillingTypeViewModel> fieldTicketBillingTypeViewModels = (from e in db.FieldTicketBillingType
                                                                                              where e.Status != (int)StatusEnum.Deleted
                                                                                              orderby e.BillingTypeName ascending
                                                                                              select new FieldTicketBillingTypeViewModel()
                                                                                              {
                                                                                                  BillingTypeId = e.BillingTypeId,
                                                                                                  BillingTypeName = e.BillingTypeName.Trim(),
                                                                                                  CodeName = e.CodeName.Trim(),
                                                                                                  Note = e.Note,
                                                                                                  CreatedBy = e.CreatedBy,
                                                                                                  CreatedDate = e.CreatedDate,
                                                                                                  UpdatedBy = e.UpdatedBy,
                                                                                                  UpdatedDate = e.UpdatedDate,
                                                                                                  Status = e.Status,
                                                                                                  IsSystemRecord = e.IsSystemRecord,
                                                                                                  BranchesName = string.Join(" @,@ ", (from b in db.BranchLocation
                                                                                                                                    join blm in db.BillingTypeBranchMapping on b.BranchId equals blm.BranchId
                                                                                                                                    where blm.BillingTypeId == e.BillingTypeId
                                                                                                                                    select b.BranchLocationName))
                                                                                              });

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    fieldTicketBillingTypeViewModels = fieldTicketBillingTypeViewModels.Where(e => e.BillingTypeName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                      (e.CodeName != null && e.CodeName.ToLower().Contains(searchRequest.searchText.ToLower())));
                }
                fieldTicketBillingTypeViewModels = fieldTicketBillingTypeViewModels.ApplyFiltering(searchRequest.request.Filters);
                fieldTicketBillingTypeViewModelData.Total = fieldTicketBillingTypeViewModels.Count();
                fieldTicketBillingTypeViewModels = fieldTicketBillingTypeViewModels.ApplySorting(searchRequest.request.Sorts);
                fieldTicketBillingTypeViewModels = fieldTicketBillingTypeViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                fieldTicketBillingTypeViewModelData.Data = fieldTicketBillingTypeViewModels.ToList();
                response.Data = fieldTicketBillingTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBillingTypeRepo GetAllFieldTicketBillingType - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetFieldTicketBillingType(string billingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                FieldTicketBillingTypeViewModel fieldTicketBillingTypeViewModel = (from e in db.FieldTicketBillingType
                                                                                 where e.Status != (int)StatusEnum.Deleted && e.BillingTypeId.ToString() == billingTypeId
                                                                                 select new FieldTicketBillingTypeViewModel()
                                                                                 {
                                                                                     BillingTypeId = e.BillingTypeId,
                                                                                     BillingTypeName = e.BillingTypeName,
                                                                                     CodeName = e.CodeName,
                                                                                     Note = e.Note,
                                                                                     CreatedBy = e.CreatedBy,
                                                                                     CreatedDate = e.CreatedDate,
                                                                                     UpdatedBy = e.UpdatedBy,
                                                                                     UpdatedDate = e.UpdatedDate,
                                                                                     Status = e.Status,
                                                                                     IsSystemRecord = e.IsSystemRecord
                                                                                 }).FirstOrDefault();
                if (fieldTicketBillingTypeViewModel != null)
                {
                    fieldTicketBillingTypeViewModel.BranchsIds = (from am in db.BillingTypeBranchMapping
                                                                 where am.BillingTypeId == fieldTicketBillingTypeViewModel.BillingTypeId
                                                                 select am.BranchId).ToList();

                    fieldTicketBillingTypeViewModel.ListOfBranchs = (from r in db.BranchLocation
                                                                    where r.Status == (int)StatusEnum.Active
                                                                    orderby r.BranchLocationName ascending
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = r.BranchLocationName,
                                                                        Value = r.BranchId.ToString(),
                                                                    }).ToList();
                    foreach (long selectedValue in fieldTicketBillingTypeViewModel.BranchsIds)
                    {
                        foreach (SelectListItem item in fieldTicketBillingTypeViewModel.ListOfBranchs)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    fieldTicketBillingTypeViewModel.ListOfGLCodeIncome = (from title in db.EquipmentGLCode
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
                    fieldTicketBillingTypeViewModel.GLCodeIdIncomeIds = (from am in db.BillingTypeGlCodeMapping
                                                                        where am.BillingTypeId == fieldTicketBillingTypeViewModel.BillingTypeId
                                                                        select am.GLCodeId).ToList();

                    response.Data = fieldTicketBillingTypeViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBillingTypeRepo GetFieldTicketBillingType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public FieldTicketBillingTypeViewModel Add()
        {
            try
            {
                FieldTicketBillingTypeViewModel fieldTicketBillingType = new FieldTicketBillingTypeViewModel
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
                return fieldTicketBillingType;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBillingTypeRepo Add - {ex}");
                return null;
            }
        }
        public ApiResponseModel SaveFieldTicketBillingType(FieldTicketBillingTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                FieldTicketBillingType fieldTicketBillingType;
                if (request.BillingTypeId != Guid.Empty)//Update
                {
                    fieldTicketBillingType = db.FieldTicketBillingType.FirstOrDefault(p => p.BillingTypeId == request.BillingTypeId);
                    fieldTicketBillingType.UpdatedBy = request.UpdatedBy;
                    fieldTicketBillingType.UpdatedDate = request.UpdatedDate;
                    db.Entry(fieldTicketBillingType).State = EntityState.Modified;

                    #region Delete & Insert  BillingTypeBranchMapping

                    List<BillingTypeBranchMapping> oldBillingTypeBranchMappingList = db.BillingTypeBranchMapping.Where(p => p.BillingTypeId == request.BillingTypeId).ToList();
                    if (oldBillingTypeBranchMappingList != null && oldBillingTypeBranchMappingList.Count > 0)
                    {
                        db.BillingTypeBranchMapping.RemoveRange(oldBillingTypeBranchMappingList);
                    }
                    if (request.BranchsIds != null)
                    {
                        List<BillingTypeBranchMapping> billingTypeBranchMappings = request.BranchsIds.Select(p => new BillingTypeBranchMapping
                        {
                            BillingTypeId = request.BillingTypeId,
                            BranchId = p,
                        }).ToList();
                        if (billingTypeBranchMappings != null && billingTypeBranchMappings.Count > 0)
                        {
                            db.BillingTypeBranchMapping.AddRange(billingTypeBranchMappings);
                        }
                    }
                    #endregion


                    #region Delete & Insert  BillingTypeBranchMapping

                    List<BillingTypeGlCodeMapping> oldBillingTypeGlCodeMappingList = db.BillingTypeGlCodeMapping.Where(p => p.BillingTypeId == request.BillingTypeId).ToList();
                    if (oldBillingTypeGlCodeMappingList != null && oldBillingTypeGlCodeMappingList.Count > 0)
                    {
                        db.BillingTypeGlCodeMapping.RemoveRange(oldBillingTypeGlCodeMappingList);
                    }
                    if (request.GLCodeIdIncomeIds != null)
                    {
                        List<BillingTypeGlCodeMapping> billingTypeGlCodeMappings = request.GLCodeIdIncomeIds.Select(p => new BillingTypeGlCodeMapping
                        {
                            Id = Guid.NewGuid(),
                            BillingTypeId = request.BillingTypeId,
                            GLCodeId = p,
                        }).ToList();
                        if (billingTypeGlCodeMappings != null && billingTypeGlCodeMappings.Count > 0)
                        {
                            db.BillingTypeGlCodeMapping.AddRange(billingTypeGlCodeMappings);
                        }
                    }
                    #endregion
                }
                else //Insert
                {
                    fieldTicketBillingType = new FieldTicketBillingType
                    {
                        BillingTypeId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.FieldTicketBillingType.Add(fieldTicketBillingType);
                }
                fieldTicketBillingType.BillingTypeName = request.BillingTypeName;
                fieldTicketBillingType.CodeName = request.CodeName;
                fieldTicketBillingType.Note = request.Note;
                fieldTicketBillingType.IsSystemRecord = request.IsSystemRecord;
                db.SaveChanges();
                if (request.BillingTypeId == Guid.Empty)
                {
                    #region Insert In  BranchLocationCustomerMapping
                    if (request.BranchsIds != null)
                    {
                        List<BillingTypeBranchMapping> billingTypeBranchMappings = request.BranchsIds.Select(p => new BillingTypeBranchMapping
                        {
                            BillingTypeId = fieldTicketBillingType.BillingTypeId,
                            BranchId = p
                        }).ToList();
                        if (billingTypeBranchMappings != null && billingTypeBranchMappings.Count > 0)
                        {
                            db.BillingTypeBranchMapping.AddRange(billingTypeBranchMappings);
                        }
                    }
                    if (request.GLCodeIdIncomeIds != null)
                    {
                        List<BillingTypeGlCodeMapping> billingTypeGlCodeMappings = request.GLCodeIdIncomeIds.Select(p => new BillingTypeGlCodeMapping
                        {
                            Id = Guid.NewGuid(),
                            BillingTypeId = fieldTicketBillingType.BillingTypeId,
                            GLCodeId = p,
                        }).ToList();
                        if (billingTypeGlCodeMappings != null && billingTypeGlCodeMappings.Count > 0)
                        {
                            db.BillingTypeGlCodeMapping.AddRange(billingTypeGlCodeMappings);
                        }
                    }

                    db.SaveChanges();
                    #endregion
                }
                response.Message = $"Ticket Billing Type {CommonString.SaveMsg}";
                response.Data = fieldTicketBillingType.BillingTypeId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBillingTypeRepo SaveFieldTicketBillingType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel DeleteFieldTicketBillingType(string billingTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.JobTicket.Count(p => p.BillingTypeId.ToString() == billingTypeId);
                if (usedCount > 0)
                    message = "Job Ticket";
                else if (usedCount <= 0)
                {
                    usedCount = db.LeaseLocationsAFEHistory.Count(p => p.BillingTypeId.ToString() == billingTypeId);
                    message = "Lease Locations AFE History";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not Ticket Billing Type because it is already used in {message}.";
                    return response;
                }
                FieldTicketBillingType equipmentGLCode = db.FieldTicketBillingType.FirstOrDefault(p => p.BillingTypeId.ToString() == billingTypeId);
                if (equipmentGLCode != null)
                {
                    equipmentGLCode.Status = (int)StatusEnum.Deleted;
                    db.Entry(equipmentGLCode).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Ticket Billing Type Name {CommonString.DeleteMsg}";
                    response.Data = equipmentGLCode.BillingTypeId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBillingTypeRepo DeleteFieldTicketBillingType - {ex}");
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
                    string billingTypeId = item.ToString();

                    int usedCount = 0;
                    string message = "";
                    usedCount = db.JobTicket.Count(p => p.BillingTypeId.ToString() == billingTypeId);
                    if (usedCount > 0)
                        message = "Job Ticket";
                    else if (usedCount <= 0)
                    {
                        usedCount = db.LeaseLocationsAFEHistory.Count(p => p.BillingTypeId.ToString() == billingTypeId);
                        message = "Lease Locations AFE History";
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not Ticket Billing Type because it is already used in {message}.";
                        return response;
                    }
                    FieldTicketBillingType equipmentGLCode = db.FieldTicketBillingType.FirstOrDefault(p => p.BillingTypeId.ToString() == billingTypeId);
                    if (equipmentGLCode != null)
                    {
                        equipmentGLCode.Status = (int)StatusEnum.Deleted;
                        db.Entry(equipmentGLCode).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Data = equipmentGLCode.BillingTypeId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"Ticket Billing Type Name {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBillingTypeRepo DeleteFieldTicketBillingType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateFieldTicketBillingType(string billingTypeName, Guid billingTypeId)
        {
            try
            {
                bool Isdup = false;
                if (billingTypeId != Guid.Empty)
                    Isdup = db.FieldTicketBillingType.Any(p => p.BillingTypeName == billingTypeName && p.BillingTypeId != billingTypeId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.FieldTicketBillingType.Any(p => p.BillingTypeName == billingTypeName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"FieldTicketBillingTypeRepo IsDuplicateFieldTicketBillingType - {ex}");
                return false;
            }
        }

        public ApiResponseModel BillingTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.FieldTicketBillingType
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby e.BillingTypeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = e.BillingTypeName.Trim(),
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
                _logger.LogError($"FieldTicketBillingTypeRepo BillingTypeNameFilter - {ex}");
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
                var ListOfFilter = (from e in db.FieldTicketBillingType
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
                _logger.LogError($"FieldTicketBillingTypeRepo BillingTypeCodeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BillingTypeCodeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
