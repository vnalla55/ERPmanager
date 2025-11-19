using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class TicketCategoryMappingController : Controller
    {
        private readonly ILogger<TicketCategoryMappingController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public TicketCategoryMappingController(ILogger<TicketCategoryMappingController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves dynamic grid view columns for the "TicketCategoryMapping" grid and sets them in the ViewBag.
        /// The method sends a request to the API to fetch the column definitions and assigns them to `ViewBag.CloumnList`.
        /// If the API response is successful and contains data, it is deserialized and stored in the ViewBag; otherwise, `ViewBag.CloumnList` is set to null.
        /// </summary>
        /// <returns>
        /// The view associated with this action, with dynamic grid columns set in the ViewBag.
        /// </returns>
        /// <remarks>
        /// Requires the user to have "View" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=TicketCategoryMapping", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            // Serve the V2 view as the default implementation
            return View("V2");
        }

        [ValidateUserPermission("View")]
        [HttpGet]
        public async Task<IActionResult> GetCustomersItemName(string itemName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(itemName) || string.Equals(itemName, "undefined", StringComparison.OrdinalIgnoreCase))
                {
                    return Json(new { success = false, customers = new List<string>() });
                }

                // Decode
                itemName = System.Net.WebUtility.UrlDecode(itemName);

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                // Original path-based endpoint
                var url = $"api/v2/ticket-category-mapping/items/{System.Net.WebUtility.UrlEncode(itemName)}/customers?includeSubs=true";
                var response = await _apiHelper.GetAsync(url, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(new { success = true, customers = response.Data });
                }
                return Json(new { success = true, customers = new List<string>() });
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping GetCustomersItemName - {ex.Message}");
                return Json(new { success = false, error = ex.Message, customers = new List<string>() });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCategoryCounts()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("api/v2/ticket-category-mapping/counts", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response.Data);
                }
                return Json(new { });
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping GetCategoryCounts - {ex.Message}");
                return Json(new { });
            }
        }
        public IActionResult V2()
        {
            return RedirectToAction("Index");
        }

        [ValidateUserPermission("View")]
        [HttpGet]
        public IActionResult V2Test()
        {
            return View();
        }

        // V2 proxy endpoints (Web -> API) to ensure auth/base URL handled consistently
        // New alias endpoints without V2 prefix
        [HttpGet]
        public async Task<IActionResult> Items(int page = 1, int pageSize = 50, string search = null, string filter = null, string sortField = null, string sortDir = null)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var url = $"api/v2/ticket-category-mapping/items?page={page}&pageSize={pageSize}&search={System.Net.WebUtility.UrlEncode(search ?? string.Empty)}&filter={System.Net.WebUtility.UrlEncode(filter ?? string.Empty)}&sortBy={System.Net.WebUtility.UrlEncode(sortField ?? string.Empty)}&sortDir={System.Net.WebUtility.UrlEncode(sortDir ?? string.Empty)}";
                response = await _apiHelper.GetAsync(url, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response.Data);
                }
                return Json(new { Data = new List<object>(), Total = 0 });
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping Items - {ex.Message}");
                return Json(new { Data = new List<object>(), Total = 0 });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Codes(string itemName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                // Prefer query variant to avoid encoded slash and routing issues
                var url = $"api/v2/ticket-category-mapping/items/codes?itemName={System.Net.WebUtility.UrlEncode(itemName ?? string.Empty)}";
                response = await _apiHelper.GetAsync(url, tokenValue);

                // Return the Data portion directly for Kendo Grid
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response.Data);
                }

                // Return empty array if no data
                return Json(new List<object>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping Codes - {ex.Message}");
                // Return empty array on error
                return Json(new List<object>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Counts()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var url = $"api/v2/ticket-category-mapping/counts";
                response = await _apiHelper.GetAsync(url, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response.Data);
                }
                return Json(new { Total = 0, Counts = new Dictionary<string, int>() });
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping Counts - {ex.Message}");
                return Json(new { Total = 0, Counts = new Dictionary<string, int>() });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Customers(string itemName, int top = 50)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                // Prefer query-string variant to avoid encoded-slash issues in route segments
                var url = $"api/v2/ticket-category-mapping/items/customers?itemName={System.Net.WebUtility.UrlEncode(itemName ?? string.Empty)}&top={top}&includeSubs=true";
                response = await _apiHelper.GetAsync(url, tokenValue);

                // Return the Data portion directly
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response.Data);
                }

                // Return empty array if no data
                return Json(new List<string>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping Customers - {ex.Message}");
                // Return empty array on error
                return Json(new List<string>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("api/v2/ticket-category-mapping/categories", tokenValue);

                // Return the Data portion directly for Kendo DropDownList
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response.Data);
                }

                // Return empty array if no data
                return Json(new List<object>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping Categories - {ex.Message}");
                // Return empty array on error
                return Json(new List<object>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Assign(string itemName, [FromBody] AssignCategoryProxy body)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                // Use query-string based endpoint to avoid encoded-slash issues in route segments
                var url = $"api/v2/ticket-category-mapping/items/assign-category?itemName={System.Net.WebUtility.UrlEncode(itemName ?? string.Empty)}";
                string requestBody = JsonConvert.SerializeObject(new { categoryId = body?.CategoryId ?? 0 }, Formatting.Indented);
                response = await _apiHelper.PostAsync(url, requestBody, tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping Assign - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                return Json(response);
            }
        }

        public class AssignCategoryProxy
        {
            public long CategoryId { get; set; }
        }

        /// <summary>
        /// Saves the dynamic grid column configurations for the "TicketCategoryMapping" grid.
        /// The method accepts a list of grid columns, serializes the data, and sends it to the API for saving.
        /// If the column list is empty, the method returns a response with a data value of 0.
        /// Exceptions are logged, and the method returns the API response or an error response in case of failure.
        /// </summary>
        /// <param name="columnList">A list of grid columns to be saved.</param>
        /// <returns>A JSON response indicating the result of the save operation.</returns>
        public async Task<IActionResult> SaveGridColumnDynamic(List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList.Count() == 0)
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = "TicketCategoryMapping";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configurations for the "TicketCategoryMapping" grid.
        /// The method sends a request to the API to fetch the column configurations and returns the data as a JSON response.
        /// Exceptions are logged, and the method returns the API response or an error response in case of failure.
        /// </summary>
        /// <returns>A JSON response containing the dynamic grid column configurations for the "TicketCategoryMapping" grid.</returns>
        /// <remarks>
        /// No specific permissions are required for this action, but proper authentication is necessary to access the API.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=TicketCategoryMapping", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves a list of price sheets based on the provided search text and data source request.
        /// The method sends a request to the API to fetch price sheet data, and returns the data formatted as a JSON response.
        /// Exceptions are logged, and an error response is returned in case of failure.
        /// </summary>
        /// <param name="request">The data source request model containing paging and sorting information.</param>
        /// <param name="SearchText">The text to search for within the price sheets. If null or whitespace, it defaults to an empty string.</param>
        /// <returns>A JSON response containing the price sheet data and total count, or a false value if the request fails.</returns>
        [HttpPost]
        public async Task<IActionResult> GetAllPriceSheet([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("TicketCategoryMapping/GetPriceSheets", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PriceSheetMasterViewModelData objDataResponse = JsonConvert.DeserializeObject<PriceSheetMasterViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
                    return Json(result);
                }
                else
                {
                    return Json(false);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"TicketCategoryMapping - GetAllPriceSheet  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the data required for adding a new price sheet and returns a partial view with the data.
        /// The method sends a request to the API to get the initial data for the price sheet.
        /// If the API response is successful and contains data, it is deserialized and passed to the partial view.
        /// In case of failure, a new `PriceSheetMasterViewModel` is passed to the partial view.
        /// Exceptions are logged, and a new `PriceSheetMasterViewModel` is returned in case of an error.
        /// </summary>
        /// <returns>A partial view containing the data for adding a new price sheet or a new `PriceSheetMasterViewModel` in case of an error.</returns>
        /// <remarks>
        /// Requires the user to have "Add" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddPriceSheet()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TicketCategoryMapping/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PriceSheetMasterViewModel priceSheetMasterViewModel = JsonConvert.DeserializeObject<PriceSheetMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("_AddTicketCategoryMapping", priceSheetMasterViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddTicketCategoryMapping", new PriceSheetMasterViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping - AddTicketCategoryMapping  {ex.Message}");
                return PartialView("_AddTicketCategoryMapping", new PriceSheetMasterViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a price sheet based on the provided `PriceSheetMasterViewModel` data.
        /// The method serializes the request data and sends it to the API for saving or updating.
        /// If the API response is successful and contains data, it is returned as a JSON response.
        /// In case of failure, the method returns the API response.
        /// Exceptions are logged, and an error response is returned in case of an error.
        /// </summary>
        /// <param name="request">The `PriceSheetMasterViewModel` object containing the data to be saved or updated.</param>
        /// <returns>A JSON response indicating the result of the save or update operation.</returns>
        /// <remarks>
        /// No specific permissions are required for this action, but proper authentication is necessary to access the API.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(PriceSheetMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("TicketCategoryMapping/Save", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"TicketCategoryMapping - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the data required for editing a price sheet and returns a partial view with the data.
        /// The method sends a request to the API to get the data for the specified price sheet ID.
        /// If the API response is successful and contains data, it is deserialized and passed to the partial view.
        /// In case of failure, a new `PriceSheetMasterViewModel` is passed to the partial view.
        /// Exceptions are logged, and an error response is returned in case of an error.
        /// </summary>
        /// <param name="priceSheetId">The ID of the price sheet to be edited.</param>
        /// <returns>A partial view containing the data for editing the price sheet or a new `PriceSheetMasterViewModel` in case of an error.</returns>
        /// <remarks>
        /// Requires the user to have "Update" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(long priceSheetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TicketCategoryMapping/Edit?id=" + priceSheetId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PriceSheetMasterViewModel priceSheetMasterViewModel = JsonConvert.DeserializeObject<PriceSheetMasterViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddTicketCategoryMapping", priceSheetMasterViewModel);
                }
                return PartialView("_AddTicketCategoryMapping", new PriceSheetMasterViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"TicketCategoryMapping - Edit  {ex.Message}");
                return Json(response);
            }
        }

        
        public async Task<IActionResult> GetCategoryList(long categoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TicketCategoryMapping/GetCategoryList?categoryId=" + categoryId, tokenValue);
                List<PriceSheetMasterViewModel> list = JsonConvert.DeserializeObject<List<PriceSheetMasterViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"TicketCategoryMapping - GetCategoryList  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a price sheet with the specified ID.
        /// The method sends a request to the API to delete the price sheet and returns the result as a JSON response.
        /// Exceptions are logged, and an error response is returned in case of failure.
        /// </summary>
        /// <param name="Id">The ID of the price sheet to be deleted.</param>
        /// <returns>A JSON response indicating the result of the delete operation.</returns>
        /// <remarks>
        /// Requires the user to have "Delete" permissions as specified by the <see cref="ValidateUserPermission"/> attribute.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("TicketCategoryMapping/Delete?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"TicketCategoryMapping - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves item category filter options and returns them as a JSON response.
        /// The method sends a request to the API to fetch the item categories and returns the data as a JSON response.
        /// Exceptions are logged, and an error response is returned in case of failure.
        /// </summary>
        /// <returns>A JSON response containing a list of item category filter options.</returns>
        public async Task<IActionResult> ItemCategoryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TicketCategoryMapping/ItemCategoryFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"TicketCategoryMapping - ItemCategoryFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves JT category filter options and returns them as a JSON response.
        /// The method sends a request to the API to fetch the JT categories and returns the data as a JSON response.
        /// Exceptions are logged, and an error response is returned in case of failure.
        /// </summary>
        /// <returns>A JSON response containing a list of JT category filter options.</returns>
        /// <remarks>
        /// No specific permissions are required for this action, but proper authentication is necessary to access the API.
        /// </remarks>
        public async Task<IActionResult> JTCategoryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("TicketCategoryMapping/JTCategoryFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(data);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"TicketCategoryMapping - JTCategoryFilter  {ex.Message}");
                return Json(response);
            }
        }

        public byte[] FileContents { get; set; }

        public async Task<ActionResult> ExportAllAssigned([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();

            request.PageSize = int.MaxValue;
            request.Page = 1;

            Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
            {
                searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
            };

            string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("TicketCategoryMapping/GetPriceSheets", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                PriceSheetMasterViewModelData objDataResponse = JsonConvert.DeserializeObject<PriceSheetMasterViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Associated Job Ticket Category", typeof(string));
                dataTable.Columns.Add("Item Category", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[2];
                    values[0] = item.JobTicketCategoryName;
                    values[1] = item.CategoryName;

                    dataTable.Rows.Add(values);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add(dataTable, "Data");

                    // Automatically adjust column width based on content
                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        FileContents = stream.ToArray();
                    }
                }

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TicketCategoryMapping.xlsx");
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Retrieves uncategorized ItemCodes for the bulk assignment grid.
        /// </summary>
        /// <param name="request">The data source request model containing paging and sorting information.</param>
        /// <param name="SearchText">The text to search for within the uncategorized items.</param>
        /// <returns>A JSON response containing the uncategorized items data and total count.</returns>
        [HttpPost]
        public async Task<IActionResult> GetUncategorizedItems([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("TicketCategoryMapping/GetUncategorizedItems", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UncategorizedItemsData objDataResponse = JsonConvert.DeserializeObject<UncategorizedItemsData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    var result = new DataSourceResult() { Data = objDataResponse.Data, Total = objDataResponse.Total };
                    return Json(result);
                }
                else
                {
                    return Json(false);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"TicketCategoryMapping - GetUncategorizedItems  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Bulk assigns JobTicketCategory to multiple selected ItemCodes.
        /// </summary>
        /// <param name="request">The bulk assignment request containing ItemCode IDs and JobTicketCategory ID.</param>
        /// <returns>A JSON response indicating the result of the bulk assignment operation.</returns>
        [HttpPost]
        public async Task<IActionResult> BulkAssignCategory(BulkCategoryAssignmentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("TicketCategoryMapping/BulkAssignCategory", requestBody, tokenValue);

                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"TicketCategoryMapping - BulkAssignCategory  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the bulk assignment modal for assigning JobTicketCategory to uncategorized items.
        /// </summary>
        /// <returns>A partial view for the bulk assignment modal.</returns>
        public async Task<IActionResult> BulkAssignModal()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                // Get JobTicketCategories for dropdown (excluding Employee category as per requirements)
                var viewModel = new BulkCategoryAssignmentViewModel();

                // Use existing JTCategoryFilter endpoint to get job ticket categories
                response = await _apiHelper.GetAsync("TicketCategoryMapping/JTCategoryFilter", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> jobTicketCategories = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.JobTicketCategories = jobTicketCategories;
                }
                else
                {
                    ViewBag.JobTicketCategories = new List<SelectListItem>();
                }

                return PartialView("_BulkAssignModal", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"TicketCategoryMapping - BulkAssignModal  {ex.Message}");
                return PartialView("_BulkAssignModal", new BulkCategoryAssignmentViewModel());
            }
        }
    }
}
