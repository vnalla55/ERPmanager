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
    public interface IPriceSheetMasterRepo
    {
        /// <summary>
        /// Get all price sheet from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPriceSheets(SearchRequestModel searchRequest);

        /// <summary>
        /// Get price sheet by perticular price sheet id from database.
        /// </summary>
        /// <param name="id">The price sheet identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPriceSheet(long id);

        /// <summary>
        /// Insert or update price sheet in database.
        /// </summary>
        /// <param name="request"><see cref="PriceSheetMasterViewModel"/>The PriceSheetMaster model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SavePriceSheet(PriceSheetMasterViewModel request);

        /// <summary>
        /// Delete price sheet by perticular price sheet id from database.
        /// </summary>
        /// <param name="id">The PriceSheet identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeletePriceSheet(long id);

        /// <summary>
        /// Get dropdown list data like ItemCategory,JobTicketCategoryName.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// This is use for grid column item category dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ItemCategoryFilter();

        /// <summary>
        /// This is use for grid column job ticket category dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel JTCategoryFilter();
        ApiResponseModel GetCategoryList(long categoryId);


    }

    public class PriceSheetMasterRepo : IPriceSheetMasterRepo
    {
        private readonly ILogger<PriceSheetMasterRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public PriceSheetMasterRepo(ILogger<PriceSheetMasterRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }
        public ApiResponseModel GetPriceSheetsOld(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                PriceSheetMasterViewModelData priceSheetMasterViewModelData = new PriceSheetMasterViewModelData();
                IQueryable<PriceSheetMasterViewModel> priceSheetMasterViewModel = (from e in db.PriceSheetMaster
                                                                                   join ic in db.ItemCategory on e.CategoryId equals ic.ItemCategoryId
                                                                                   join m in db.JobTicketCategory on e.JobTicketCategoryId equals m.Id into aa
                                                                                   from ajtcat in aa.DefaultIfEmpty()
                                                                                   where e.Status != (int)StatusEnum.Deleted
                                                                                   orderby ic.ItemCategoryName
                                                                                   select new PriceSheetMasterViewModel()
                                                                                   {
                                                                                       Id = e.Id,
                                                                                       CategoryId = e.CategoryId,
                                                                                       CategoryName = ic.ItemCategoryName,
                                                                                       JobTicketCategoryId = e.JobTicketCategoryId,
                                                                                       JobTicketCategoryName = ajtcat.Name,
                                                                                       CreatedBy = e.CreatedBy,
                                                                                       CreatedDate = e.CreatedDate,
                                                                                       UpdatedBy = e.UpdatedBy,
                                                                                       UpdatedDate = e.UpdatedDate,
                                                                                       Status = e.Status
                                                                                   });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    priceSheetMasterViewModel = priceSheetMasterViewModel.Where(e => e.CategoryName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                    e.JobTicketCategoryName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                priceSheetMasterViewModel = priceSheetMasterViewModel.ApplyFiltering(searchRequest.request.Filters);
                priceSheetMasterViewModelData.Total = priceSheetMasterViewModel.Count();
                priceSheetMasterViewModel = priceSheetMasterViewModel.ApplySorting(searchRequest.request.Sorts);
                priceSheetMasterViewModel = priceSheetMasterViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                priceSheetMasterViewModelData.Data = priceSheetMasterViewModel.ToList();
                response.Data = priceSheetMasterViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PriceSheetMasterRepo GetPriceSheets - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPriceSheets(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                PriceSheetMasterViewModelData priceSheetMasterViewModelData = new PriceSheetMasterViewModelData();
                IQueryable<PriceSheetMasterViewModel> priceSheetMasterViewModel = (from jc in db.JobTicketCategory
                                                                                   where jc.Status != (int)StatusEnum.Deleted
                                                                                   orderby jc.Name
                                                                                   select new PriceSheetMasterViewModel()
                                                                                   {
                                                                                       JobTicketCategoryId = jc.Id,
                                                                                       JobTicketCategoryName = jc.Name,
                                                                                       CreatedBy = jc.CreatedBy,
                                                                                       CreatedDate = jc.CreatedDate,
                                                                                       UpdatedBy = jc.UpdatedBy,
                                                                                       UpdatedDate = jc.UpdatedDate,
                                                                                       Status = jc.Status
                                                                                   });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    priceSheetMasterViewModel = priceSheetMasterViewModel.Where(e => e.CategoryName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                    e.JobTicketCategoryName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                priceSheetMasterViewModel = priceSheetMasterViewModel.ApplyFiltering(searchRequest.request.Filters);
                priceSheetMasterViewModelData.Total = priceSheetMasterViewModel.Count();
                priceSheetMasterViewModel = priceSheetMasterViewModel.ApplySorting(searchRequest.request.Sorts);
                priceSheetMasterViewModel = priceSheetMasterViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                var categories = priceSheetMasterViewModel.ToList();
                var jobTicketCategoryId = categories.Select(s => s.JobTicketCategoryId).ToList();

                // Fetch data from the database for matching categories
                var priceSheetMasterData = db.PriceSheetMaster
                    .Where(s => s.Status != (int)StatusEnum.Deleted && jobTicketCategoryId.Contains(s.JobTicketCategoryId)) // Corrected condition
                    .Select(p => new { p.CategoryId, p.JobTicketCategoryId, p.Id })
                    .ToList();

                foreach (var item in categories)
                {
                    // Filter priceSheetMasterData for the current category
                    var categoryIds = priceSheetMasterData
                        .Where(p => p.JobTicketCategoryId == item.JobTicketCategoryId)
                        .Select(p => p.CategoryId)
                        .ToList();

                    // Fetch job ticket category names for the filtered IDs
                    item.CategoryName = string.Join(", ", db.ItemCategory
                        .Where(j => j.Status != (int)StatusEnum.Deleted && categoryIds.Contains(j.ItemCategoryId))
                        .Take(5)
                        .Select(j => j.ItemCategoryName));
                    //item.Id = priceSheetMasterData
                    //    .FirstOrDefault(p => p.JobTicketCategoryId == item.JobTicketCategoryId).Id;
                }
                priceSheetMasterViewModelData.Data = categories;
                response.Data = priceSheetMasterViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PriceSheetMasterRepo GetPriceSheets - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetPriceSheet(long id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PriceSheetMasterViewModel priceSheetMasterViewModel = (from a in db.PriceSheetMaster
                                                                       join b in db.ItemCategory on a.CategoryId equals b.ItemCategoryId into bb
                                                                       from cat in bb.DefaultIfEmpty()
                                                                       where a.Status != (int)StatusEnum.Deleted
                                                                       && a.JobTicketCategoryId == id
                                                                       select new PriceSheetMasterViewModel()
                                                                       {
                                                                           Id = a.Id,
                                                                           CategoryId = a.CategoryId,
                                                                           CategoryName = cat.ItemCategoryName,
                                                                           JobTicketCategoryId = a.JobTicketCategoryId,
                                                                           CreatedBy = a.CreatedBy,
                                                                           CreatedDate = a.CreatedDate,
                                                                           UpdatedBy = a.UpdatedBy,
                                                                           UpdatedDate = a.UpdatedDate,
                                                                           Status = a.Status
                                                                       }).FirstOrDefault();
                if (priceSheetMasterViewModel == null)
                {
                    priceSheetMasterViewModel = new PriceSheetMasterViewModel();
                    priceSheetMasterViewModel.JobTicketCategoryId = id;
                }
                priceSheetMasterViewModel.ListOfItemCategory = (from s in db.ItemCategory
                                                                where s.Status == (int)StatusEnum.Active
                                                                orderby s.ItemCategoryName ascending
                                                                select new CategorySelectListItem()
                                                                {
                                                                    CategoryName = s.ItemCategoryName,
                                                                    Id = s.ItemCategoryId,
                                                                    ParentId = s.ParentCategoryId == null ? 0 : s.ParentCategoryId,
                                                                    ParentCategoryName = s.ParentCategoryId != null ? db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == s.ParentCategoryId).ItemCategoryName : string.Empty,
                                                                }).ToList();
                priceSheetMasterViewModel.ListOfJobTicketCategoryName = (from s in db.JobTicketCategory
                                                                         where s.Status == (int)StatusEnum.Active
                                                                         orderby s.Name ascending
                                                                         select new SelectListItem()
                                                                         {
                                                                             Text = s.Name,
                                                                             Value = s.Id.ToString()
                                                                         }).ToList();

                priceSheetMasterViewModel.CategoryIds = db.PriceSheetMaster.Where(p => p.JobTicketCategoryId == id).Select(p => p.CategoryId).ToList();

                response.Data = priceSheetMasterViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PriceSheetMasterRepo GetPriceSheet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetPriceSheet failed.";
            }
            return response;
        }

        public ApiResponseModel SavePriceSheet(PriceSheetMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.Id != Guid.Empty)
                {
                    //Isdup = db.PriceSheetMaster.Any(p => request.CategoryIds.Any(c => c == p.CategoryId)
                    //         && p.Id != request.Id
                    //         && p.Status != (int)StatusEnum.Deleted);
                }
                else
                    Isdup = db.PriceSheetMaster.Any(p => request.CategoryIds.Any(c => c == p.CategoryId) && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Ticket Category Mapping {CommonString.AlreadyExist}";
                    return response;
                }
                if (request.Id != Guid.Empty)//Update
                {
                    //priceSheetMaster = db.PriceSheetMaster.FirstOrDefault(p => p.Id == request.Id);
                    //priceSheetMaster.UpdatedBy = request.UpdatedBy;
                    //priceSheetMaster.UpdatedDate = request.UpdatedDate;
                    //db.Entry(priceSheetMaster).State = EntityState.Modified;

                    var exisingList = db.PriceSheetMaster.Where(p => p.JobTicketCategoryId == request.JobTicketCategoryId).ToList();
                    if (exisingList.Any())
                    {
                        db.PriceSheetMaster.RemoveRange(exisingList);
                    }

                }
                //else //Insert
                //{
                //    priceSheetMaster = new PriceSheetMaster
                //    {
                //        CreatedBy = request.CreatedBy,
                //        CreatedDate = request.CreatedDate,
                //        Status = (int)StatusEnum.Active
                //    };
                //    db.PriceSheetMaster.Add(priceSheetMaster);
                //}
                foreach (var item in request.CategoryIds)
                {
                    PriceSheetMaster priceSheetMaster = new PriceSheetMaster();
                    priceSheetMaster.CategoryId = item;
                    priceSheetMaster.JobTicketCategoryId = request.JobTicketCategoryId;
                    priceSheetMaster.CreatedBy = request.CreatedBy;
                    priceSheetMaster.CreatedDate = request.CreatedDate;
                    priceSheetMaster.Status = (int)StatusEnum.Active;
                    db.PriceSheetMaster.Add(priceSheetMaster);
                }

                db.SaveChanges();
                response.Message = $"Ticket Category Mapping {CommonString.SaveMsg}";
                //response.Data = priceSheetMaster.Id;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PriceSheetMasterRepo SavePriceSheet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Ticket Category Mapping {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeletePriceSheet(long id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<PriceSheetMaster> priceSheetMasters = db.PriceSheetMaster.Where(p => p.JobTicketCategoryId == id).ToList();
                foreach (var priceSheetMaster in priceSheetMasters)
                {
                    priceSheetMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(priceSheetMaster).State = EntityState.Modified;
                }
                db.SaveChanges();
                response.Message = "Ticket Category Mapping has been Deleted.";
                //else
                //{
                //    response.Code = (int)HttpStatusCode.NotFound;
                //    response.Message = CommonString.NoRecordFound;
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError($"PriceSheetMasterRepo DeletePriceSheet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Delete Ticket Category Mapping failed.";
            }
            return response;
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PriceSheetMasterViewModel priceSheetMasterViewModel = new PriceSheetMasterViewModel
                {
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
                    ListOfJobTicketCategoryName = (from s in db.JobTicketCategory
                                                   where s.Status == (int)StatusEnum.Active
                                                   select new SelectListItem()
                                                   {
                                                       Text = s.Name,
                                                       Value = s.Id.ToString()
                                                   }).ToList()
                };
                response.Data = priceSheetMasterViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PriceSheetMasterRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Add failed";
            }
            return response;
        }

        public ApiResponseModel ItemCategoryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from a in db.PriceSheetMaster
                                    join b in db.ItemCategory on a.CategoryId equals b.ItemCategoryId into bb
                                    from cat in bb.DefaultIfEmpty()
                                    where a.Status != (int)StatusEnum.Deleted
                                    orderby cat.ItemCategoryName
                                    select new SelectListItem()
                                    {
                                        Text = cat.ItemCategoryName.Trim(),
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
                    response.Message = "ItemCategoryFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PriceSheetMasterRepo ItemCategoryFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ItemCategoryFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel JTCategoryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.PriceSheetMaster
                                    join m in db.JobTicketCategory on e.JobTicketCategoryId equals m.Id into aa
                                    from ajtcat in aa.DefaultIfEmpty()
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby ajtcat.Name
                                    select new SelectListItem()
                                    {
                                        Text = ajtcat.Name.Trim(),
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
                    response.Message = "JTCategoryFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PriceSheetMasterRepo JTCategoryFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"JTCategoryFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetCategoryList(long id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                List<PriceSheetMasterViewModel> list = (from e in db.JobTicketCategory
                                                        join pm in db.PriceSheetMaster on e.Id equals pm.JobTicketCategoryId
                                                        join c in db.ItemCategory on pm.CategoryId equals c.ItemCategoryId
                                                        where e.Id == id
                                                        && c.Status != (int)StatusEnum.Deleted
                                                        && pm.Status != (int)StatusEnum.Deleted
                                                        && e.Status != (int)StatusEnum.Deleted
                                                        select new PriceSheetMasterViewModel
                                                        {
                                                            Id = pm.Id,
                                                            CategoryId = pm.CategoryId,
                                                            CategoryName = c.ItemCategoryName,
                                                            JobTicketCategoryId = pm.JobTicketCategoryId,
                                                            JobTicketCategoryName = e.Name,
                                                            CreatedBy = pm.CreatedBy,
                                                            CreatedDate = pm.CreatedDate,
                                                            UpdatedBy = pm.UpdatedBy,
                                                            UpdatedDate = pm.UpdatedDate,
                                                            Status = pm.Status
                                                        }).ToList();
                response.Data = list;

            }
            catch (Exception ex)
            {
                _logger.LogError($"PriceSheetMasterRepo GetCategoryListStr - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetCategoryListStr failed.";
            }
            return response;
        }
    }
}
