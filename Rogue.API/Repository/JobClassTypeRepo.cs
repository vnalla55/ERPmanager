using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IJobClassTypeRepo
    {
        /// <summary>
        /// Get all job class type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJobClassType(SearchRequestModel searchRequest);

        /// <summary>
        /// Get job class type by perticular job class type id from database.
        /// </summary>
        /// <param name="jobClassTypeId">The JobClassType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetJobClassType(Guid jobClassTypeId);

        /// <summary>
        /// Insert or update job class type in database.
        /// </summary>
        /// <param name="request"><see cref="JobClassTypeViewModel"/>The JobClassType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveJobClassType(JobClassTypeViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete job class type by perticular job class type id from database.
        /// </summary>
        /// <param name="jobClassTypeId">The JobClassType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteJobClassType(Guid jobClassTypeId);
        ApiResponseModel AllDelete(List<Guid> ids);

        /// <summary>
        /// Check job class type duplicate exist or not in database
        /// </summary>
        /// <param name="jobClassTypeName">The job class type name identifier.</param>
        /// <param name="jobClassTypeId">The job class type identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateJobClassTypeName(string jobClassTypeName, Guid jobClassTypeId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="JobClassTypeViewModel"/> object.
        /// </returns>
        JobClassTypeViewModel Add();
        public ApiResponseModel FillBillingTypeBasedOnBranch(List<long> branchIds);

        /// <summary>
        /// This is use for grid column job class type name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel JobClassTypeNameFilter();

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class JobClassTypeRepo : IJobClassTypeRepo
    {
        private readonly ILogger<JobClassTypeRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;


        public JobClassTypeRepo(ILogger<JobClassTypeRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests)
        {
            _logger = logger;
            db = _db;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
        }

        public ApiResponseModel GetAllJobClassType(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                JobClassTypeViewModelData jobClassTypeViewModelData = new JobClassTypeViewModelData();
                IQueryable<JobClassTypeViewModel> jobClassTypeViewModels = (from j in db.JobClassType
                                                                            where j.Status != (int)StatusEnum.Deleted
                                                                            select new JobClassTypeViewModel()
                                                                            {
                                                                                JobClassTypeId = j.JobClassTypeId,
                                                                                JobClassTypeName = j.JobClassTypeName.Trim(),
                                                                                TaxApplicable = j.TaxApplicable,
                                                                                Note = j.Note,
                                                                                CreatedBy = j.CreatedBy,
                                                                                CreatedDate = j.CreatedDate,
                                                                                UpdatedBy = j.UpdatedBy,
                                                                                UpdatedDate = j.UpdatedDate,
                                                                                Status = j.Status,
                                                                                BranchesName = string.Join(" @,@ ", (from b in db.BranchLocation
                                                                                                                     join blm in db.JobClassTypeBranchMapping on b.BranchId equals blm.BranchId
                                                                                                                     where blm.JobClassTypeId == j.JobClassTypeId
                                                                                                                     select b.BranchLocationName)),
                                                                                BilligTypeName = string.Join(" @,@ ", (from b in db.FieldTicketBilingType
                                                                                                                       join blm in db.JobClassTypeBillingTypesMapping on b.BilingTypeId equals blm.BillingTypeId
                                                                                                                       where blm.JobClassTypeId == j.JobClassTypeId
                                                                                                                       select b.BilingTypeName)),
                                                                                ItemCategoryName = string.Join(" @,@ ", (from b in db.ItemCategory
                                                                                                                         join blm in db.JobClassTypeItemCategoryMapping on b.ItemCategoryId equals blm.ItemCategoryId
                                                                                                                         where blm.JobClassTypeId == j.JobClassTypeId
                                                                                                                         select b.ItemCategoryName)),
                                                                                ApprovedStatus = j.ApprovedStatus,
                                                                                ApprovedBy = j.ApprovedBy,
                                                                                RejectReason = j.RejectReason ?? "",
                                                                                 // Fetch associated GL Codes (Income)
                                                                        ListOfGLCodeIncome = (from mapping in db.JobClassTypeGLCodeMapping
                                                                                              join glCode in db.EquipmentGLCode on mapping.EquipmentGLCodeId equals glCode.EquipmentGLCodeId
                                                                                              where mapping.JobClassTypeId == j.JobClassTypeId
                                                                                              select new GlCodeSelectListItem()
                                                                                              {
                                                                                                  GLCode = glCode.GLCode + " - " + glCode.GLName
                                                                                              }).ToList()
                                                                            });

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    jobClassTypeViewModels = jobClassTypeViewModels.Where(l => l.JobClassTypeName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                            (l.TaxApplicable != null && l.TaxApplicable.ToLower().Contains(searchRequest.searchText.ToLower()))
                                            // || (l.BranchesName.ToLower().Contains(searchRequest.searchText.ToLower()))
                                            );
                }
                jobClassTypeViewModels = jobClassTypeViewModels.ApplyFiltering(searchRequest.request.Filters);
                jobClassTypeViewModelData.Total = jobClassTypeViewModels.Count();
                jobClassTypeViewModels = jobClassTypeViewModels.ApplySorting(searchRequest.request.Sorts);
                jobClassTypeViewModels = jobClassTypeViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                //var stopwatch = Stopwatch.StartNew();
                //try
                //{
                //    jobClassTypeViewModelData.Data = jobClassTypeViewModels.ToList();
                //    stopwatch.Stop();
                //    _logger.LogInformation($"Query Execution Time: {stopwatch.ElapsedMilliseconds} ms");
                //}
                //catch (Exception ex)
                //{
                //    stopwatch.Stop();
                //    _logger.LogError($"Query Failed after {stopwatch.ElapsedMilliseconds} ms - {ex}");
                //    return new ApiResponseModel { Code = 500, Message = "Internal Server Error", Data = null };
                //}
                jobClassTypeViewModelData.Data = jobClassTypeViewModels.ToList();
                response.Data = jobClassTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobClassTypeRepo GetAllJobClassType - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetJobClassType(Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                JobClassTypeViewModel jobClassTypeViewModel = (from j in db.JobClassType
                                                               where j.Status != (int)StatusEnum.Deleted
                                                               && j.JobClassTypeId == jobClassTypeId
                                                               select new JobClassTypeViewModel()
                                                               {
                                                                   JobClassTypeId = j.JobClassTypeId,
                                                                   JobClassTypeName = j.JobClassTypeName,
                                                                   TaxApplicable = j.TaxApplicable,
                                                                   Note = j.Note,
                                                                   CreatedBy = j.CreatedBy,
                                                                   CreatedDate = j.CreatedDate,
                                                                   UpdatedBy = j.UpdatedBy,
                                                                   UpdatedDate = j.UpdatedDate,
                                                                   Status = j.Status,
                                                                   ApprovedStatus = j.ApprovedStatus,
                                                                   ApprovedBy = j.ApprovedBy,
                                                                   RejectReason = j.RejectReason ?? ""
                                                               }).FirstOrDefault();
                if (jobClassTypeViewModel != null)
                {
                    jobClassTypeViewModel.BranchsIds = (from am in db.JobClassTypeBranchMapping
                                                        where am.JobClassTypeId == jobClassTypeViewModel.JobClassTypeId
                                                        select am.BranchId).ToList();

                    jobClassTypeViewModel.ListOfBranchs = (from r in db.BranchLocation
                                                           where r.Status == (int)StatusEnum.Active
                                                           orderby r.BranchLocationName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = r.BranchLocationName,
                                                               Value = r.BranchId.ToString(),
                                                           }).ToList();
                    foreach (long selectedValue in jobClassTypeViewModel.BranchsIds)
                    {
                        foreach (SelectListItem item in jobClassTypeViewModel.ListOfBranchs)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    jobClassTypeViewModel.BillingTypeIds = (from am in db.JobClassTypeBillingTypesMapping
                                                            where am.JobClassTypeId == jobClassTypeViewModel.JobClassTypeId
                                                            select am.BillingTypeId).ToList();

                    jobClassTypeViewModel.ListOfBillingTypes = (from bm in db.BilingTypeBranchMapping
                                                                join r in db.FieldTicketBilingType on bm.BilingTypeId equals r.BilingTypeId
                                                                where r.Status == (int)StatusEnum.Active && jobClassTypeViewModel.BranchsIds.Contains(bm.BranchId)
                                                                orderby r.BilingTypeName ascending
                                                                select new SelectListItem()
                                                                {
                                                                    Text = r.BilingTypeName,
                                                                    Value = r.BilingTypeId.ToString(),
                                                                })
                   .AsEnumerable()  // Convert to IEnumerable to allow LINQ methods
                   .GroupBy(x => x.Value)
                   .Select(g => g.First()) // Pick the first distinct entry
                   .ToList();
                    foreach (Guid selectedValue in jobClassTypeViewModel.BillingTypeIds)
                    {
                        foreach (SelectListItem item in jobClassTypeViewModel.ListOfBillingTypes)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    jobClassTypeViewModel.ItemCategoryIds = (from am in db.JobClassTypeItemCategoryMapping
                                                             where am.JobClassTypeId == jobClassTypeViewModel.JobClassTypeId
                                                             select am.ItemCategoryId).ToList();

                    //jobClassTypeViewModel.ListOfBillingTypes = (from r in db.ItemCategory
                    //                                            where r.Status == (int)StatusEnum.Active
                    //                                            orderby r.ItemCategoryName ascending
                    //                                            select new SelectListItem()
                    //                                            {
                    //                                                Text = r.ItemCategoryName,
                    //                                                Value = r.ItemCategoryId.ToString(),
                    //                                            }).ToList();
                    //foreach (Guid selectedValue in jobClassTypeViewModel.BillingTypeIds)
                    //{
                    //    foreach (SelectListItem item in jobClassTypeViewModel.ListOfBillingTypes)
                    //    {
                    //        if (selectedValue.ToString() == item.Value.ToLower())
                    //            item.Selected = true;
                    //    }
                    //}
                    jobClassTypeViewModel.ListOfItemCategory = (from s in db.ItemCategory
                                                                where s.Status == (int)StatusEnum.Active
                                                                orderby s.ItemCategoryName ascending
                                                                select new CategorySelectListItem()
                                                                {
                                                                    CategoryName = s.ItemCategoryName,
                                                                    Id = s.ItemCategoryId,
                                                                    ParentId = s.ParentCategoryId == null ? 0 : s.ParentCategoryId,
                                                                    ParentCategoryName = s.ParentCategoryId != null ? db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == s.ParentCategoryId).ItemCategoryName : string.Empty,
                                                                }).ToList();
       
                    jobClassTypeViewModel.ListOfGLCodeIncome = (from title in db.EquipmentGLCode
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
                    jobClassTypeViewModel.GLCodeIdIncomeIds = (from am in db.JobClassTypeGLCodeMapping
                                                               where am.JobClassTypeId == jobClassTypeViewModel.JobClassTypeId
                                                                        select am.EquipmentGLCodeId).ToList();
                    response.Data = jobClassTypeViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobClassTypeRepo GetJobClassType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public JobClassTypeViewModel Add()
        {
            try
            {
                JobClassTypeViewModel jobClassTypeViewModel = new JobClassTypeViewModel
                {
                    ListOfBranchs = (from r in db.BranchLocation
                                     where r.Status == (int)StatusEnum.Active
                                     orderby r.BranchLocationName ascending
                                     select new SelectListItem()
                                     {
                                         Text = r.BranchLocationName,
                                         Value = r.BranchId.ToString(),
                                     }).ToList(),
                    //ListOfBillingTypes = (from r in db.FieldTicketBilingType
                    //                 where r.Status == (int)StatusEnum.Active
                    //                 orderby r.BilingTypeName ascending
                    //                 select new SelectListItem()
                    //                 {
                    //                     Text = r.BilingTypeName,
                    //                     Value = r.BilingTypeId.ToString(),
                    //                 }).ToList(),
                    //ItemCategory = (from r in db.ItemCategory
                    //                      where r.Status == (int)StatusEnum.Active
                    //                      orderby r.ItemCategoryName ascending
                    //                      select new SelectListItem()
                    //                      {
                    //                          Text = r.ItemCategoryName,
                    //                          Value = r.ItemCategoryId.ToString(),
                    //                      }).ToList()
                    ListOfItemCategory = (from s in db.ItemCategory
                                          where s.Status == (int)StatusEnum.Active
                                          orderby s.ItemCategoryName ascending
                                          select new CategorySelectListItem()
                                          {
                                              CategoryName = s.ItemCategoryName,
                                              Id = s.ItemCategoryId,
                                              ParentId = s.ParentCategoryId == null ? 0 : s.ParentCategoryId,
                                              ParentCategoryName = s.ParentCategoryId != null ? db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == s.ParentCategoryId).ItemCategoryName : string.Empty,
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
                return jobClassTypeViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobClassTypeRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel FillBillingTypeBasedOnBranch(List<long> branchIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfBillingTypes = (from bm in db.BilingTypeBranchMapping
                                          join r in db.FieldTicketBilingType on bm.BilingTypeId equals r.BilingTypeId
                                          where r.Status == (int)StatusEnum.Active && branchIds.Contains(bm.BranchId)
                                          orderby r.BilingTypeName ascending
                                          select new SelectListItem()
                                          {
                                              Text = r.BilingTypeName,
                                              Value = r.BilingTypeId.ToString(),
                                          })
                   .AsEnumerable()  // Convert to IEnumerable to allow LINQ methods
                   .GroupBy(x => x.Value)
                   .Select(g => g.First()) // Pick the first distinct entry
                   .ToList();
                response.Data = ListOfBillingTypes;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobClassTypeRepo FillBillingTypeBasedOnBranch - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveJobClassType(JobClassTypeViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();

            using (var transaction = db.Database.BeginTransaction()) // Ensure atomicity
            {
                try
                {
                    JobClassType jobClassType;

                    if (request.JobClassTypeId != Guid.Empty) // Update existing JobClassType
                    {
                        jobClassType = db.JobClassType.FirstOrDefault(p => p.JobClassTypeId == request.JobClassTypeId);

                        if (jobClassType == null)
                        {
                            throw new Exception($"JobClassTypeId {request.JobClassTypeId} does not exist.");
                        }

                        jobClassType.UpdatedBy = request.UpdatedBy;
                        jobClassType.UpdatedDate = request.UpdatedDate;
                        db.Entry(jobClassType).State = EntityState.Modified;
                    }
                    else // Insert new JobClassType
                    {
                        jobClassType = new JobClassType
                        {
                            JobClassTypeId = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            Status = (int)StatusEnum.Active
                        };

                        db.JobClassType.Add(jobClassType);
                    }


                    jobClassType.JobClassTypeName = request.JobClassTypeName;
                    jobClassType.TaxApplicable = request.TaxApplicable;
                    jobClassType.Note = request.Note;
                    jobClassType.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                    db.SaveChanges(); // Ensure JobClassType is saved before inserting related data

                    #region Delete & Insert Mapping Data

                    // Delete old mappings only if they exist
                    var oldJobClassTypeBranchMappingList = db.JobClassTypeBranchMapping.Where(p => p.JobClassTypeId == jobClassType.JobClassTypeId).ToList();
                    if (oldJobClassTypeBranchMappingList.Any())
                    {
                        db.JobClassTypeBranchMapping.RemoveRange(oldJobClassTypeBranchMappingList);
                    }

                    var oldJobClassTypeBillingTypesMapping = db.JobClassTypeBillingTypesMapping.Where(p => p.JobClassTypeId == jobClassType.JobClassTypeId).ToList();
                    if (oldJobClassTypeBillingTypesMapping.Any())
                    {
                        db.JobClassTypeBillingTypesMapping.RemoveRange(oldJobClassTypeBillingTypesMapping);
                    }

                    var oldJobClassTypeItemCategoryMapping = db.JobClassTypeItemCategoryMapping.Where(p => p.JobClassTypeId == jobClassType.JobClassTypeId).ToList();
                    if (oldJobClassTypeItemCategoryMapping.Any())
                    {
                        db.JobClassTypeItemCategoryMapping.RemoveRange(oldJobClassTypeItemCategoryMapping);
                    }

                    var oldBillingTypeGlCodeMappingList = db.JobClassTypeGLCodeMapping.Where(p => p.JobClassTypeId == jobClassType.JobClassTypeId).ToList();
                    if (oldBillingTypeGlCodeMappingList.Any())
                    {
                        db.JobClassTypeGLCodeMapping.RemoveRange(oldBillingTypeGlCodeMappingList);
                    }

                    db.SaveChanges(); // Ensure old data is removed before inserting new mappings

                    // Insert new mappings if data is provided
                    if (request.BranchsIds != null && request.BranchsIds.Any())
                    {
                        db.JobClassTypeBranchMapping.AddRange(request.BranchsIds.Select(p => new JobClassTypeBranchMapping
                        {
                            JobClassTypeId = jobClassType.JobClassTypeId,
                            BranchId = p,
                        }));
                    }

                    if (request.BillingTypeIds != null && request.BillingTypeIds.Any())
                    {
                        db.JobClassTypeBillingTypesMapping.AddRange(request.BillingTypeIds.Select(p => new JobClassTypeBillingTypesMapping
                        {
                            JobClassTypeId = jobClassType.JobClassTypeId,
                            BillingTypeId = p,
                        }));
                    }

                    if (request.ItemCategoryIds != null && request.ItemCategoryIds.Any())
                    {
                        db.JobClassTypeItemCategoryMapping.AddRange(request.ItemCategoryIds.Select(p => new JobClassTypeItemCategoryMapping
                        {
                            JobClassTypeId = jobClassType.JobClassTypeId,
                            ItemCategoryId = p,
                        }));
                    }

                    if (request.GLCodeIdIncomeIds != null && request.GLCodeIdIncomeIds.Any())
                    {
                        db.JobClassTypeGLCodeMapping.AddRange(request.GLCodeIdIncomeIds.Select(p => new JobClassTypeGLCodeMapping
                        {
                            Id = Guid.NewGuid(),
                            JobClassTypeId = jobClassType.JobClassTypeId, // Use saved ID
                            EquipmentGLCodeId = p,
                        }));
                    }

                    db.SaveChanges(); // Save all inserted mappings
                    transaction.Commit(); // Commit transaction if everything succeeds

                    #endregion

                    response.Message = $"Job Class Type {CommonString.SaveMsg}";
                    response.Data = jobClassType.JobClassTypeId;

                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(
                        CommonString.TicketClassApproval,
                        jobClassType.JobClassTypeId.ToString(),
                        request.JobClassTypeId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy,
                        changesMadeBy,
                        request.JobClassTypeId != Guid.Empty
                    );
                }
                catch (Exception ex)
                {
                    transaction.Rollback(); // Rollback if anything fails
                    _logger.LogError($"JobClassTypeRepo SaveJobClassType - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                }
            }

            return response;
        }

        public ApiResponseModel DeleteJobClassType(Guid jobClassTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.JobTicket.Count(p => p.JobClassTypeId == jobClassTypeId);
                if (usedCount > 0)
                    message = "Job Ticket";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Job Class Type because it is already used in {message}.";
                    return response;
                }

                #region Delete   BranchLocationCustomerMapping

                List<JobClassTypeBranchMapping> oldJobClassTypeBranchMappingList = db.JobClassTypeBranchMapping.Where(p => p.JobClassTypeId == jobClassTypeId).ToList();
                if (oldJobClassTypeBranchMappingList != null && oldJobClassTypeBranchMappingList.Count > 0)
                {
                    db.JobClassTypeBranchMapping.RemoveRange(oldJobClassTypeBranchMappingList);
                }
                #endregion

                JobClassType jobClassType = db.JobClassType.FirstOrDefault(p => p.JobClassTypeId == jobClassTypeId);
                if (jobClassType != null)
                {
                    jobClassType.Status = (int)StatusEnum.Deleted;
                    db.Entry(jobClassType).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Job Class Type {CommonString.DeleteMsg}";
                    response.Data = jobClassType.JobClassTypeId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobClassTypeRepo DeleteJobClassType - {ex}");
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
                foreach (var jobClassTypeId in ids)
                {
                    int usedCount = 0;
                    string message = "";
                    usedCount = db.JobTicket.Count(p => p.JobClassTypeId == jobClassTypeId);
                    if (usedCount > 0)
                        message = "Job Ticket";
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete Job Class Type because it is already used in {message}.";
                        return response;
                    }

                    #region Delete   BranchLocationCustomerMapping

                    List<JobClassTypeBranchMapping> oldJobClassTypeBranchMappingList = db.JobClassTypeBranchMapping.Where(p => p.JobClassTypeId == jobClassTypeId).ToList();
                    if (oldJobClassTypeBranchMappingList != null && oldJobClassTypeBranchMappingList.Count > 0)
                    {
                        db.JobClassTypeBranchMapping.RemoveRange(oldJobClassTypeBranchMappingList);
                    }
                    #endregion

                    JobClassType jobClassType = db.JobClassType.FirstOrDefault(p => p.JobClassTypeId == jobClassTypeId);
                    if (jobClassType != null)
                    {
                        jobClassType.Status = (int)StatusEnum.Deleted;
                        db.Entry(jobClassType).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Data = jobClassType.JobClassTypeId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"Job Class Type {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobClassTypeRepo AllDelete - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateJobClassTypeName(string jobClassTypeName, Guid jobClassTypeId)
        {
            try
            {
                bool Isdup = false;
                if (jobClassTypeId != Guid.Empty)
                    Isdup = db.JobClassType.Any(p => p.JobClassTypeName == jobClassTypeName && p.JobClassTypeId != jobClassTypeId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.JobClassType.Any(p => p.JobClassTypeName == jobClassTypeName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobClassTypeRepo IsDuplicateJobClassTypeName - {ex}");
                return false;
            }
        }


        public ApiResponseModel JobClassTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from j in db.JobClassType
                                    where j.Status != (int)StatusEnum.Deleted
                                    orderby j.JobClassTypeName
                                    select new SelectListItem()
                                    {
                                        Text = j.JobClassTypeName.Trim(),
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
                    response.Message = " JobClassTypeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobClassTypeRepo JobClassTypeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"JobClassTypeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.JobClassType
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
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    JobClassType po = db.JobClassType.FirstOrDefault(p => p.JobClassTypeId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.TicketClassApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.JobClassTypeName;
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
                _logger.LogError($"JobClassTypeRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

    }
}
