using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.Controllers.V2
{
    [ApiController]
    [Route("api/v2/ticket-category-mapping")]
    public class TicketCategoryMappingV2Controller : ControllerBase
    {
        private readonly RogueDbContext _db;
        private readonly ILogger<TicketCategoryMappingV2Controller> _logger;
        private readonly IMemoryCache _cache;

        public TicketCategoryMappingV2Controller(RogueDbContext db, ILogger<TicketCategoryMappingV2Controller> logger, IMemoryCache cache)
        {
            _db = db;
            _logger = logger;
            _cache = cache;
        }

        [HttpGet("items")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetItems([FromQuery] int page = 1, [FromQuery] int pageSize = 50, [FromQuery] string search = null, [FromQuery] string sortBy = "ItemName", [FromQuery] string sortDir = "asc", [FromQuery] string filter = null)
        {
            try
            {
                var baseQuery = _db.ItemCode.AsNoTracking().Where(ic => ic.Status != (int)StatusEnum.Deleted);

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var s = search.ToLower();

                    // Match on ItemName or ItemDescription, OR any customer name related to an item
                    var matchingItemNamesByCustomer = (
                        from d in _db.CustomerPriceSheetDetail.AsNoTracking()
                        join sps in _db.CustomerPriceSheet.AsNoTracking() on d.CustomerPriceSheetId equals sps.CustomerPriceSheetId
                        join c in _db.Customer.AsNoTracking() on sps.CustomerId equals c.CustomerId
                        join ic2 in _db.ItemCode.AsNoTracking() on d.ItemCodeId equals ic2.ItemCodeId
                        where d.IsDeleted == false
                              && ic2.Status != (int)StatusEnum.Deleted
                              && c.CustomerName != null
                              && c.CustomerName.ToLower().Contains(s)
                        select (ic2.ItemName ?? string.Empty).Trim()
                    ).Distinct();

                    baseQuery = baseQuery.Where(ic =>
                        (ic.ItemName != null && ic.ItemName.ToLower().Contains(s)) ||
                        (ic.ItemDescription != null && ic.ItemDescription.ToLower().Contains(s)) ||
                        matchingItemNamesByCustomer.Contains((ic.ItemName ?? string.Empty).Trim())
                    );
                }

                // Group immediately after search filtering

                var grouped = from ic in baseQuery
                              group ic by (ic.ItemName ?? string.Empty).Trim() into g
                              select new
                              {
                                  ItemName = g.Key,
                                  ItemDescription = g.Max(x => x.ItemDescription),
                                  ItemCodeCount = g.Count(),
                                  TicketCategoryId = g.Max(x => x.JobTicketCategoryId),
                                  LastUpdated = g.Max(x => x.UpdatedDate)
                              };

                // Apply JobTicketCategory-based filters AFTER grouping
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var f = filter.ToLower();
                    if (f == "assigned")
                    {
                        grouped = grouped.Where(g => g.TicketCategoryId != null);
                    }
                    else if (f == "unassigned")
                    {
                        grouped = grouped.Where(g => g.TicketCategoryId == null);
                    }
                    else if (f == "equipment" || f == "fleet" || f == "haul" || f == "material" || f == "service")
                    {
                        var categoryId = _db.JobTicketCategory.AsNoTracking()
                            .Where(c => (c.Name ?? string.Empty).ToLower() == f)
                            .Select(c => (long?)c.Id)
                            .FirstOrDefault();

                        if (categoryId.HasValue)
                        {
                            grouped = grouped.Where(g => g.TicketCategoryId == categoryId.Value);
                        }
                    }
                }

                // Sorting
                bool asc = sortDir?.ToLower() != "desc";
                switch ((sortBy ?? "ItemName").ToLower())
                {
                    case "itemcodecount":
                        grouped = asc ? grouped.OrderBy(x => x.ItemCodeCount) : grouped.OrderByDescending(x => x.ItemCodeCount);
                        break;
                    case "ticketcategoryname":
                        grouped = asc ? grouped.OrderBy(x => x.TicketCategoryId) : grouped.OrderByDescending(x => x.TicketCategoryId);
                        break;
                    case "lastupdated":
                        grouped = asc ? grouped.OrderBy(x => x.LastUpdated) : grouped.OrderByDescending(x => x.LastUpdated);
                        break;
                    default:
                        grouped = asc ? grouped.OrderBy(x => x.ItemName) : grouped.OrderByDescending(x => x.ItemName);
                        break;
                }

                var total = grouped.Count();
                var pageItems = grouped.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                // Enrich with names and customers preview (top 2) per page
                var catIds = pageItems.Where(x => x.TicketCategoryId != null).Select(x => x.TicketCategoryId.Value).Distinct().ToList();
                var catMap = _db.JobTicketCategory.AsNoTracking().Where(c => catIds.Contains(c.Id)).ToDictionary(c => c.Id, c => c.Name);

                var itemNames = pageItems.Select(p => p.ItemName).Where(n => n != null).Distinct().ToList();

                // Compute customers per itemName (ItemCodeId only), per page to keep perf acceptable
                var customersByItem = new Dictionary<string, (List<string> preview, int total)>();
                foreach (var name in itemNames)
                {
                    if (!_cache.TryGetValue($"tcm:v2:cprev:{name}", out (List<string> preview, int total) cached))
                    {
                        var itemCodeIds = _db.ItemCode.AsNoTracking().Where(ic => ic.Status != (int)StatusEnum.Deleted && ic.ItemName != null && ic.ItemName.Trim() == name).Select(ic => ic.ItemCodeId).ToList();
                        if (itemCodeIds.Count == 0)
                        {
                            cached = (new List<string>(), 0);
                        }
                        else
                        {
                            var query = from d in _db.CustomerPriceSheetDetail.AsNoTracking()
                                        join s in _db.CustomerPriceSheet.AsNoTracking() on d.CustomerPriceSheetId equals s.CustomerPriceSheetId
                                        join c in _db.Customer.AsNoTracking() on s.CustomerId equals c.CustomerId
                                        where d.IsDeleted == false && d.ItemCodeId.HasValue && itemCodeIds.Contains(d.ItemCodeId.Value)
                                        select c.CustomerName;

                            var distinctCustomers = query.Distinct().OrderBy(n => n).ToList();
                            cached = (distinctCustomers.Take(2).ToList(), distinctCustomers.Count);
                        }
                        _cache.Set($"tcm:v2:cprev:{name}", cached, new MemoryCacheEntryOptions { SlidingExpiration = TimeSpan.FromMinutes(10) });
                    }
                    customersByItem[name] = cached;
                }

                var data = pageItems.Select(p => new ItemNameRowDto
                {
                    ItemName = p.ItemName,
                    ItemDescription = p.ItemDescription,
                    ItemCodeCount = p.ItemCodeCount,
                    TicketCategoryId = p.TicketCategoryId,
                    TicketCategoryName = p.TicketCategoryId.HasValue && catMap.ContainsKey(p.TicketCategoryId.Value) ? catMap[p.TicketCategoryId.Value] : (p.TicketCategoryId.HasValue ? "Assigned" : "Unassigned"),
                    CustomersPreview = customersByItem.ContainsKey(p.ItemName) ? customersByItem[p.ItemName].preview : new List<string>(),
                    CustomersTotal = customersByItem.ContainsKey(p.ItemName) ? customersByItem[p.ItemName].total : 0,
                    LastUpdated = p.LastUpdated
                }).ToList();

                return Ok(new ApiResponseModel { Data = new PagedResult<ItemNameRowDto> { Total = total, Data = data } });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetItems v2 failed");
                return StatusCode(500, new ApiResponseModel { Code = 500, Message = "Internal server error" });
            }
        }

        [HttpGet("items/{itemName}/codes")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetItemCodesByName(string itemName)
        {
            try
            {
                var trimmed = (itemName ?? string.Empty).Trim();
                var query = from ic in _db.ItemCode.AsNoTracking()
                            where ic.Status != (int)StatusEnum.Deleted && ic.ItemName != null && ic.ItemName.Trim() == trimmed
                            join icl in _db.ItemClass.AsNoTracking() on ic.ItemClassId equals icl.ItemClassId into iclJoin
                            from icl in iclJoin.DefaultIfEmpty()
                            join icat in _db.ItemCategory.AsNoTracking() on ic.ItemCategoryId equals icat.ItemCategoryId into icatJoin
                            from icat in icatJoin.DefaultIfEmpty()
                            select new ItemCodeRowDto
                            {
                                ItemCodeId = ic.ItemCodeId,
                                ItemCodeName = ic.ItemCodeName,
                                ItemDescription = ic.ItemDescription,
                                ItemCategoryName = icat != null ? icat.ItemCategoryName : string.Empty,
                                ItemClassName = icl != null ? icl.ItemClassName : string.Empty,
                                StatusName = ic.Status == (int)StatusEnum.Active ? "Active" : "Inactive"
                            };

                var list = query.OrderBy(x => x.ItemCodeName).ToList();
                return Ok(new ApiResponseModel { Data = list });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetItemCodesByName v2 failed");
                return StatusCode(500, new ApiResponseModel { Code = 500, Message = "Internal server error" });
            }
        }

        // Alternate endpoint to avoid encoded-slash issues in route segments
        [HttpGet("items/codes")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetItemCodesByNameQuery([FromQuery] string itemName)
        {
            try
            {
                var trimmed = (itemName ?? string.Empty).Trim();
                var query = from ic in _db.ItemCode.AsNoTracking()
                            where ic.Status != (int)StatusEnum.Deleted && ic.ItemName != null && ic.ItemName.Trim() == trimmed
                            join icl in _db.ItemClass.AsNoTracking() on ic.ItemClassId equals icl.ItemClassId into iclJoin
                            from icl in iclJoin.DefaultIfEmpty()
                            join icat in _db.ItemCategory.AsNoTracking() on ic.ItemCategoryId equals icat.ItemCategoryId into icatJoin
                            from icat in icatJoin.DefaultIfEmpty()
                            select new ItemCodeRowDto
                            {
                                ItemCodeId = ic.ItemCodeId,
                                ItemCodeName = ic.ItemCodeName,
                                ItemDescription = ic.ItemDescription,
                                ItemCategoryName = icat != null ? icat.ItemCategoryName : string.Empty,
                                ItemClassName = icl != null ? icl.ItemClassName : string.Empty,
                                StatusName = ic.Status == (int)StatusEnum.Active ? "Active" : "Inactive"
                            };

                var list = query.OrderBy(x => x.ItemCodeName).ToList();
                return Ok(new ApiResponseModel { Data = list });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetItemCodesByNameQuery v2 failed");
                return StatusCode(500, new ApiResponseModel { Code = 500, Message = "Internal server error" });
            }
        }

        [HttpGet("categories")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetCategories()
        {
            try
            {
                var allowed = new HashSet<string>(new[] { "equipment", "fleet", "haul", "material", "service" });
                var list = _db.JobTicketCategory.AsNoTracking()
                    .Where(c => c.Status == (int)StatusEnum.Active)
                    .ToList()
                    .Where(c => allowed.Contains((c.Name ?? string.Empty).ToLower()))
                    .OrderBy(c => c.Name)
                    .Select(c => new { c.Id, c.Name })
                    .ToList();
                return Ok(new ApiResponseModel { Data = list });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetCategories v2 failed");
                return StatusCode(500, new ApiResponseModel { Code = 500, Message = "Internal server error" });
            }
        }

        [HttpGet("items/{itemName}/customers")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetCustomersByItemName(string itemName, [FromQuery] int top = 50)
        {
            try
            {
                var trimmed = (itemName ?? string.Empty).Trim();
                var itemCodeIds = _db.ItemCode.AsNoTracking()
                    .Where(ic => ic.Status != (int)StatusEnum.Deleted && ic.ItemName != null && ic.ItemName.Trim() == trimmed)
                    .Select(ic => ic.ItemCodeId)
                    .ToList();

                if (itemCodeIds.Count == 0)
                {
                    return Ok(new ApiResponseModel { Data = new List<string>() });
                }

                if (!_cache.TryGetValue($"tcm:v2:cfull:{itemName}", out List<string> names))
                {
                    names = (from d in _db.CustomerPriceSheetDetail.AsNoTracking()
                             join s in _db.CustomerPriceSheet.AsNoTracking() on d.CustomerPriceSheetId equals s.CustomerPriceSheetId
                             join c in _db.Customer.AsNoTracking() on s.CustomerId equals c.CustomerId
                             where d.IsDeleted == false && d.ItemCodeId.HasValue && itemCodeIds.Contains(d.ItemCodeId.Value)
                             select c.CustomerName)
                            .Distinct()
                            .OrderBy(n => n)
                            .Take(top)
                            .ToList();

                    _cache.Set($"tcm:v2:cfull:{itemName}", names, new MemoryCacheEntryOptions { SlidingExpiration = TimeSpan.FromMinutes(10) });
                }

                return Ok(new ApiResponseModel { Data = names });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetCustomersByItemName v2 failed");
                return StatusCode(500, new ApiResponseModel { Code = 500, Message = "Internal server error" });
            }
        }

        // Alternate endpoint to avoid encoded-slash issues in route segments
        [HttpGet("items/customers")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetCustomersByItemNameQuery([FromQuery] string itemName, [FromQuery] int top = 50)
        {
            return GetCustomersByItemName(itemName, top);
        }

        [HttpPost("items/{itemName}/assign-category")]
        public IActionResult AssignCategory(string itemName, [FromBody] AssignCategoryRequest request)
        {
            try
            {
                if (request == null) return BadRequest(new ApiResponseModel { Code = 400, Message = "Invalid request" });

                var trimmed = (itemName ?? string.Empty).Trim();
                var items = _db.ItemCode.Where(ic => ic.Status != (int)StatusEnum.Deleted && ic.ItemName != null && ic.ItemName.Trim() == trimmed).ToList();
                if (items.Count == 0) return NotFound(new ApiResponseModel { Code = 404, Message = "ItemName not found" });

                // Unassign when CategoryId is null or <= 0
                long? categoryIdToApply = request.CategoryId > 0 ? request.CategoryId : (long?)null;

                foreach (var ic in items)
                {
                    ic.JobTicketCategoryId = categoryIdToApply;
                    ic.UpdatedDate = DateTime.UtcNow;
                }
                _db.SaveChanges();

                // Invalidate caches for this ItemName
                _cache.Remove($"tcm:v2:cprev:{itemName}");
                _cache.Remove($"tcm:v2:cfull:{itemName}");

                var msg = categoryIdToApply.HasValue ? $"Assigned category to {items.Count} variations." : $"Unassigned category for {items.Count} variations.";
                return Ok(new ApiResponseModel { Message = msg });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AssignCategory v2 failed");
                return StatusCode(500, new ApiResponseModel { Code = 500, Message = "Internal server error" });
            }
        }

        // Alternate endpoint to avoid encoded-slash issues in route segments
        // Usage: POST api/v2/ticket-category-mapping/items/assign-category?itemName=...
        [HttpPost("items/assign-category")]
        public IActionResult AssignCategoryQuery([FromQuery] string itemName, [FromBody] AssignCategoryRequest request)
        {
            return AssignCategory(itemName, request);
        }

        [HttpGet("counts")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetGlobalCounts()
        {
            try
            {
                var baseQuery = _db.ItemCode.AsNoTracking().Where(ic => ic.Status != (int)StatusEnum.Deleted);

                var totalUnique = baseQuery.Select(ic => (ic.ItemName ?? string.Empty).Trim()).Distinct().Count();
                var unassignedUnique = baseQuery.Where(ic => ic.JobTicketCategoryId == null)
                    .Select(ic => (ic.ItemName ?? string.Empty).Trim()).Distinct().Count();
                var assignedUnique = totalUnique - unassignedUnique;

                // Main categories
                var categories = new[] { "equipment", "fleet", "haul", "material", "service" };
                var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                // Unassigned
                counts["unassigned"] = unassignedUnique;

                // Assigned per category
                var q = from ic in baseQuery.Where(x => x.JobTicketCategoryId != null)
                        join jtc in _db.JobTicketCategory.AsNoTracking() on ic.JobTicketCategoryId equals jtc.Id
                        select new { ItemName = (ic.ItemName ?? string.Empty).Trim(), Category = jtc.Name };

                foreach (var cat in categories)
                {
                    var c = q.Where(x => (x.Category ?? string.Empty).ToLower() == cat)
                        .Select(x => x.ItemName).Distinct().Count();
                    counts[cat] = c;
                }

                // Active customers across all item codes
                var customersActive = (from d in _db.CustomerPriceSheetDetail.AsNoTracking()
                                       join ic in _db.ItemCode.AsNoTracking() on d.ItemCodeId equals ic.ItemCodeId
                                       join s in _db.CustomerPriceSheet.AsNoTracking() on d.CustomerPriceSheetId equals s.CustomerPriceSheetId
                                       join c in _db.Customer.AsNoTracking() on s.CustomerId equals c.CustomerId
                                       where d.IsDeleted == false && ic.Status != (int)StatusEnum.Deleted
                                       select c.CustomerName)
                                      .Distinct()
                                      .Count();

                return Ok(new ApiResponseModel
                {
                    Data = new
                    {
                        Total = totalUnique,
                        Assigned = assignedUnique,
                        Unassigned = unassignedUnique,
                        CustomersActive = customersActive,
                        Counts = counts
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetGlobalCounts v2 failed");
                return StatusCode(500, new ApiResponseModel { Code = 500, Message = "Internal server error" });
            }
        }
    }
}

