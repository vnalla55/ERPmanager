using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ItemClassController : Controller
    {
        private readonly ILogger<ItemClassController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public ItemClassController(ILogger<ItemClassController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the main view for item classes, including grid view column configurations.
        /// </summary>
        /// <param name="isListlocation">A string indicating whether to display list locations.</param>
        /// <returns>
        /// The view for item classes with dynamically loaded grid columns based on the configuration for "ItemClass".
        /// </returns>
        /// <remarks>
        /// This method sets a value in `TempData` based on the `isListlocation` parameter, which may influence the view's behavior.
        /// It retrieves grid column configuration dynamically from the `Common/GetGridViewColumnDynamic` endpoint using
        /// the provided `gridName` ("ItemClass"). The retrieved configuration is deserialized into a list of 
        /// `GridViewColumnDynamicViewModel` and assigned to `ViewBag.CloumnList` for use in the view. If the API call fails or
        /// no data is returned, `ViewBag.CloumnList` is set to `null`. This allows the view to render with the appropriate
        /// columns based on the current configuration.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation)
        {
            TempData["IsListLocation"] = isListlocation;
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ItemClass", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            return View();
        }

        /// <summary>
        /// Saves or updates the dynamic grid columns configuration for the "ItemClass" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the column configurations to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the operation. If the <paramref name="columnList"/> is empty, it returns a response with data set to 0.
        /// Otherwise, it returns the result of the API call to save or update the grid column configuration.
        /// </returns>
        /// <remarks>
        /// This method checks if the provided list of columns is empty. If it is, the method returns a JSON response with a data value of 0.
        /// Otherwise, it creates an instance of <see cref="AddGirdColumn"/> to hold the list of columns and the grid name ("ItemClass").
        /// It then serializes this instance into a JSON request body and sends it to the API endpoint "Common/SaveGridColumn" using a POST request.
        /// The method handles any exceptions by logging the error and returning the response from the API call.
        /// </remarks>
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
                agc.GridName = "ItemClass";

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
                _logger.LogError($"ItemClass - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid columns configuration for the "ItemClass" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configuration. The result will have a success code and data if the retrieval is successful.
        /// Otherwise, it returns the response from the API call, which may indicate an error or no data.
        /// </returns>
        /// <remarks>
        /// This method fetches the current grid column configuration for the "ItemClass" grid by sending a GET request to the API endpoint
        /// "Common/GetGridViewColumnDynamic" with the grid name as a query parameter. It includes an authorization token obtained from
        /// the user's claims in the request. The method handles any exceptions by logging the error and returning the response from the
        /// API call.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ItemClass", tokenValue);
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
                _logger.LogError($"ItemClass - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of equipment classes based on the provided search text and data source request.
        /// </summary>
        /// <param name="request">The data source request containing paging and sorting information.</param>
        /// <param name="SearchText">The text to filter the equipment classes. If null or whitespace, no filtering is applied.</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> with the equipment class data and total count. If the retrieval is
        /// successful, the result will include the data and total count. If the request fails or the response is not successful, the method
        /// returns false or an error response indicating the failure.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model with the provided search text and data source request, serializes it to JSON, and
        /// sends it as a POST request to the API endpoint "ItemClass/GetAllItemClass" with an authorization token. If the response is
        /// successful, it deserializes the data into <see cref="ItemClassViewModelData"/> and returns a <see cref="DataSourceResult"/> containing
        /// the data and total count. Exceptions are logged, and an appropriate error response is returned in case of failure.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllEquipmentClass([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("ItemClass/GetAllItemClass", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemClassViewModelData objDataResponse = JsonConvert.DeserializeObject<ItemClassViewModelData>(response.Data.ToString());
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

                _logger.LogError($"ItemClass - GetAllEquipmentClass  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding a new equipment class or initializes it for update based on the response from the API.
        /// </summary>
        /// <param name="isListlocation">A string parameter indicating the location or context for listing equipment classes. 
        /// This value is stored in <see cref="TempData"/> for later use in the view.</param>
        /// <returns>
        /// A view for adding or updating an equipment class. If the API call to "ItemClass/Add" is successful and returns data,
        /// the view is populated with the <see cref="ItemClassViewModel"/> data. If the API call fails or returns no data, 
        /// an empty <see cref="ItemClassViewModel"/> is returned to the view. In case of an exception, an empty view model is used, 
        /// and the error is logged.
        /// </returns>
        /// <remarks>
        /// This method retrieves data from the API endpoint "ItemClass/Add" and deserializes it into an <see cref="ItemClassViewModel"/>.
        /// If the API response is successful, it sets the `IsViewOnly` flag to `false` and `IsAddUpdateText` to "Save" to prepare the
        /// view for adding a new equipment class or updating an existing one. If the API response is not successful, it still returns
        /// a view with an empty <see cref="ItemClassViewModel"/>. Any exceptions encountered during this process are logged.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddEquipmentClass(string isListlocation)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemClass/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemClassViewModel itemClassViewModel = JsonConvert.DeserializeObject<ItemClassViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    return View(itemClassViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Save";
                    return View(new ItemClassViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClass - AddEquipmentClass  {ex.Message}");
                return View(new ItemClassViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an equipment class based on the provided <see cref="ItemClassViewModel"/> data.
        /// </summary>
        /// <param name="request">An instance of <see cref="ItemClassViewModel"/> containing the data for the equipment class to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the save or update operation. The response is derived from the API endpoint "ItemClass/Save".
        /// If the API call is successful and the data is not null, the response from the API is returned as JSON. If the API call is not successful,
        /// the response returned will still be in JSON format but may indicate an error or unsuccessful operation. In case of an exception,
        /// an error response with a status code of 500 (Internal Server Error) is returned, and the error details are logged.
        /// </returns>
        /// <remarks>
        /// This method serializes the <see cref="ItemClassViewModel"/> into a JSON string and sends it to the API endpoint "ItemClass/Save" using a POST request.
        /// It uses the token retrieved from the user's claims for authentication. The method handles the API response and returns the result
        /// to the client. Any exceptions encountered during this process are logged with an appropriate error message.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(ItemClassViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ItemClass/Save", requestBody, tokenValue);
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

                _logger.LogError($"ItemClass - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of an equipment class for editing based on the provided identifier.
        /// </summary>
        /// <param name="eqclassid">The unique identifier of the equipment class to be edited.</param>
        /// <param name="isListlocation">A flag indicating whether the edit operation is related to a specific list location.</param>
        /// <returns>
        /// The view for editing the equipment class, populated with the details of the class identified by <paramref name="eqclassid"/>.
        /// If the API call is successful and data is returned, the view "AddEquipmentClass" is populated with the data and returned.
        /// If the API call fails or no data is found, the method returns null. In case of an exception, an error response with status code 500
        /// (Internal Server Error) is returned, and the error details are logged.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "ItemClass/Edit" with the specified equipment class ID. It retrieves the data for
        /// the equipment class and populates the view with this data for editing. The method uses a token retrieved from the user's claims for
        /// authentication. Any exceptions during this process are logged, and an appropriate error response is returned.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string eqclassid, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemClass/Edit?itemClassId=" + eqclassid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemClassViewModel equipmentGLCodeViewModel = JsonConvert.DeserializeObject<ItemClassViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddEquipmentClass", equipmentGLCodeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemClass - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the details of an equipment class based on the provided identifier.
        /// </summary>
        /// <param name="eqclassid">The unique identifier of the equipment class to view details for.</param>
        /// <returns>
        /// The view displaying details of the equipment class identified by <paramref name="eqclassid"/>. If the API call is successful and data
        /// is returned, the view is populated with this data and returned. If no data is found or the API call fails, the method returns null.
        /// In case of an exception, an error response with status code 500 (Internal Server Error) is returned, and the error details are logged.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "ItemClass/Edit" with the specified equipment class ID to retrieve the details for
        /// viewing. The method uses a token retrieved from the user's claims for authentication. Any exceptions during this process are logged, and
        /// an appropriate error response is returned.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string eqclassid)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemClass/Edit?itemClassId=" + eqclassid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemClassViewModel equipmentGLCodeViewModel = JsonConvert.DeserializeObject<ItemClassViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(equipmentGLCodeViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemClass - DetailView  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes an equipment class identified by the specified ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the equipment class to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation. If the API call is successful and the data is deleted, the response
        /// will reflect this status. If the delete operation fails or if no data is returned, the response will indicate the failure.
        /// In case of an exception, the method returns a JSON response with status code 500 (Internal Server Error) and logs the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API endpoint "ItemClass/Delete" with the specified equipment class ID to perform the delete operation.
        /// The method uses a token retrieved from the user's claims for authentication. Any exceptions during the process are logged, and an error response
        /// with status code 500 is returned if an issue occurs.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ItemClass/Delete?itemClassId=" + Id, tokenValue);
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

                _logger.LogError($"ItemClass - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item classes for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of item classes as <see cref="SelectListItem"/> objects if the API call is successful.
        /// If the API call fails or no data is returned, the response will reflect this status.
        /// In case of an exception, the method returns a JSON response with status code 500 (Internal Server Error) and logs the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetAllItemClass" to retrieve a list of item classes. The method uses a token
        /// retrieved from the user's claims for authentication. The list of item classes is deserialized into <see cref="SelectListItem"/> objects
        /// and returned in the JSON response. If an error occurs during the process, the method logs the error and returns a JSON response with an
        /// appropriate error code.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ItemClassFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllItemClass", tokenValue);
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
                _logger.LogError($"ItemClass - ItemClassFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item categories for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of item categories as <see cref="SelectListItem"/> objects if the API call is successful.
        /// If the API call fails or no data is returned, the response will reflect this status.
        /// In case of an exception, the method returns a JSON response with status code 500 (Internal Server Error) and logs the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetAllItemCat" to retrieve a list of item categories. The method uses a token
        /// retrieved from the user's claims for authentication. The list of item categories is deserialized into <see cref="SelectListItem"/> objects
        /// and returned in the JSON response. If an error occurs during the process, the method logs the error and returns a JSON response with an
        /// appropriate error code.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ItemCatFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetAllItemCat", tokenValue);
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
                _logger.LogError($"ItemClass - ItemCatFilter  {ex.Message}");
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "ItemClass/GetApproveBy" endpoint to fetch all available approval filters.
        /// It deserializes the response data into a list of `SelectListItem` objects and returns it as a JSON response.
        /// </remarks>
        /// <returns>
        /// A JSON response containing a list of approval filters as `SelectListItem` objects.
        /// If an error occurs, it returns a JSON response with an error code and message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> ApproveByFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ItemClass/GetApproveBy", tokenValue);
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
                _logger.LogError($"ItemClass - ApproveByFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of status options excluding the "Draft" status.
        /// </summary>
        /// <remarks>
        /// This method constructs a list of `EnumModel` objects representing the possible values of the `ApprovedStatusEnum` enum.
        /// It filters out the "Draft" status from the list before returning it as a JSON response.
        /// </remarks>
        /// <returns>
        /// A JSON response containing a list of status options with their values and names, excluding the "Draft" status.
        /// </returns>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }
        public async Task<IActionResult> ChangeApprovedStatus(List<long> ids, int approvedStatus, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdsLong = ids,
                    ApprovedStatus = approvedStatus,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ItemClass/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        if (approvedStatus == 2)
                        {
                            response.Message = $"Item Class(s): {ApprovedName} status changed to Approved successfully.";
                        }
                        else
                        {
                            response.Message = $"Item Class(s): {ApprovedName} status changed to Rejected successfully.";
                        }
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"Item Class(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Item Class(s): {ApprovedName} status changed to Approved successfully. " +
                                               $"Item Class(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"Item Class(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"Item Class(s): {ApprovedName} status changed to Approved successfully.";
                        }
                    }

                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ItemClass - ChangeApprovedStatus  {ex.Message}");
            }
            return Json(response);
        }
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AllDelete(List<long> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(ids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ItemClass/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"ItemClass - AllDelete  {ex.Message}");
                return Json(response);
            }
        }
    }
}

