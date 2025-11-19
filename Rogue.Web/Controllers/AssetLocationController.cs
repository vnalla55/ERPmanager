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
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class AssetLocationController : Controller
    {
        private readonly ILogger<AssetLocationController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public AssetLocationController(ILogger<AssetLocationController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for asset locations, including dynamic grid view columns.
        /// </summary>
        /// <remarks>
        /// This method retrieves the grid view column configuration for the "AssetLocation" grid from an API.
        /// It populates the `ViewBag.CloumnList` with the grid column configuration to be used in the view.
        /// If the API call is successful and returns data, the column configuration is deserialized and set in the `ViewBag`.
        /// Otherwise, the `ViewBag.CloumnList` is set to null.
        /// </remarks>
        /// <returns>
        /// The index view for asset locations with the grid view column configuration.
        /// </returns>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AssetLocation", tokenValue);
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
        /// Saves or updates the grid column configuration for the "AssetLocation" grid.
        /// </summary>
        /// <param name="columnList">The list of grid columns to be saved or updated.</param>
        /// <remarks>
        /// This method processes the list of grid columns provided in the <paramref name="columnList"/> parameter.
        /// If the list is empty, the response is set with a data value of 0.
        /// Otherwise, the method constructs an `AddGirdColumn` object with the provided columns and the grid name "AssetLocation".
        /// It then serializes this object to JSON and sends a POST request to the API to save or update the grid column configuration.
        /// The method returns a JSON response based on the API call result.
        /// </remarks>
        /// <returns>
        /// A JSON response indicating the result of the save or update operation.
        /// </returns>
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
                agc.GridName = "AssetLocation";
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
                _logger.LogError($"AssetLocation - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the "AssetLocation" grid.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the API to fetch the current grid column configuration for the grid named "AssetLocation".
        /// It uses the token obtained from the user's claims for authentication.
        /// If the API call is successful and returns data, it is returned as a JSON response.
        /// Otherwise, the method returns the JSON response with the result of the API call.
        /// </remarks>
        /// <returns>
        /// A JSON response containing the grid column configuration data if the API call is successful, or the result of the API call otherwise.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AssetLocation", tokenValue);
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
                _logger.LogError($"AssetLocation - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of asset locations based on the specified search criteria.
        /// </summary>
        /// <param name="request">The data source request parameters, including pagination and sorting information.</param>
        /// <param name="SearchText">The text used to filter the asset locations.</param>
        /// <returns>
        /// A JSON response containing a `DataSourceResult` object with the list of asset locations and the total count.
        /// If the API call is successful and data is returned, the data is included in the JSON response.
        /// If there is an error during processing, a JSON response with the error details is returned.
        /// </returns>
        /// <remarks>
        /// This method constructs a search request model using the provided search text and data source request parameters,
        /// serializes it to JSON, and sends it to the API for processing. It then deserializes the API response into
        /// an `AssetLocationViewModelData` object and returns a `DataSourceResult` containing the data and total count.
        /// In case of errors, an internal server error response is returned.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllAssetLocation([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("AssetLocation/GetAllAssetLocation", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetLocationViewModelData objDataResponse = JsonConvert.DeserializeObject<AssetLocationViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"AssetLocation - GetAllAssetLocation  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the data required for adding a new asset location and returns a partial view for adding asset location details.
        /// </summary>
        /// <returns>
        /// A partial view containing the form for adding a new asset location.
        /// If the API call is successful and data is returned, the partial view is populated with the retrieved data.
        /// If the API call fails or an error occurs, a partial view with a new, empty `AssetLocationViewModel` is returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to fetch the necessary data for adding a new asset location.
        /// It then deserializes the API response into an `AssetLocationViewModel` object and passes it to the partial view.
        /// In case of errors, an empty `AssetLocationViewModel` is passed to the partial view, allowing the user to still access the form.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddAssetLocation()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AssetLocation/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetLocationViewModel assetLocationViewModel = JsonConvert.DeserializeObject<AssetLocationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("_AddAssetLocation", assetLocationViewModel);
                }
                else
                {
                    return PartialView("_AddAssetLocation", new PriceSheetMasterViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetLocation - AddAssetLocation  {ex.Message}");
                return PartialView("_AddAssetLocation", new PriceSheetMasterViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an asset location based on the provided view model.
        /// </summary>
        /// <param name="request">The <see cref="AssetLocationViewModel"/> view model containing the asset location data to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save or update operation.
        /// The response will contain details about the operation status and any relevant data or error messages.
        /// </returns>
        /// <remarks>
        /// This method serializes the `AssetLocationViewModel` into a JSON string and sends it to the API for saving or updating the asset location.
        /// The method checks the response code and returns a JSON result with the status of the operation.
        /// In case of an exception, the method logs the error and returns a JSON result with an internal server error status and the error message.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(AssetLocationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("AssetLocation/Save", requestBody, tokenValue);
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

                _logger.LogError($"AssetLocation - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the asset location data for the specified ID and returns it for editing.
        /// </summary>
        /// <param name="assetLocationId">The ID of the asset location to be edited.</param>
        /// <returns>
        /// A partial view with the asset location data populated for editing.
        /// If the operation is successful, the view will display the existing asset location details.
        /// If the asset location cannot be found, an empty view model will be returned.
        /// In case of an error, a JSON result with an internal server error status and error message will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to retrieve the asset location data for the specified ID.
        /// It then deserializes the response into an `AssetLocationViewModel` and returns a partial view for editing.
        /// If an exception occurs, the method logs the error and returns a JSON result with an internal server error status.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string asseiLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AssetLocation/Edit?assetLocationId=" + asseiLocationId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetLocationViewModel assetLocationViewModel = JsonConvert.DeserializeObject<AssetLocationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddAssetLocation", assetLocationViewModel);
                }
                return PartialView("_AddAssetLocation", new PriceSheetMasterViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"AssetLocation - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes the asset location with the specified ID.
        /// </summary>
        /// <param name="Id">The ID of the asset location to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the delete operation.
        /// If the operation is successful, the response will contain the result of the delete action.
        /// If the asset location cannot be found or the delete operation fails, the response will still contain relevant information.
        /// In case of an error, a JSON result with an internal server error status and error message will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API to remove the asset location with the specified ID.
        /// If an exception occurs during the delete operation, the method logs the error and returns a JSON result with an internal server error status.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("AssetLocation/Delete?assetLocationId=" + Id, tokenValue);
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

                _logger.LogError($"AssetLocation - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset location filters.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of asset location filters. 
        /// If the operation is successful, the response will contain a list of filter options represented as `SelectListItem` objects.
        /// If the operation fails or the data is not available, the response will still include the relevant information.
        /// In case of an error, a JSON result with an internal server error status and error message will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to fetch the asset location filter options.
        /// If an exception occurs during the fetch operation, the method logs the error and returns a JSON result with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> AssetLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/AssetLocationListFilter", tokenValue);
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
                _logger.LogError($"AssetLocation - AssetLocationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset branch location filters.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of asset branch location filters.
        /// If the operation is successful, the response will include a list of filter options represented as `SelectListItem` objects.
        /// If the operation fails or the data is not available, the response will include the relevant information or error details.
        /// In case of an exception, a JSON result with an internal server error status and error message will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to fetch asset branch location filter options.
        /// If an exception occurs during the fetch operation, the method logs the error and returns a JSON result with an internal server error status.
        /// </remarks>
        public async Task<IActionResult> AssetBrachLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/AssetBrachLocationListFilter", tokenValue);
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
                _logger.LogError($"AssetLocation - AssetBrachLocationListFilter  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> ChangeApprovedStatus(List<Guid> alIdS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = alIdS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("AssetLocation/ChangeApprovedStatus", requestBody, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? "Approved" : status == 3 ? "Rejected" : "Pending";

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal != null && jtAmodal.Count > 0)
                    {
                        // Handling the case of single JobTicket
                        if (jtAmodal.Count == 1)
                        {
                            response.Code = jtAmodal.FirstOrDefault().Code;
                            response.Message = jtAmodal.FirstOrDefault().Message;
                            return Json(response);
                        }
                        else
                        {
                            // Handling multiple JobTickets
                            if (jtAmodal.All(r => r.Status == 1)) // All approved
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.OK;
                                response.Message = $"Asset Location(s): {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"Asset Location(s): {ApprovedName} status change failed. Reason: {jtAmodal.FirstOrDefault().Message}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Some approved, some failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Asset Location(s): {ApprovedName} status changed to {statusText} successfully. And Asset Location(s): {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Asset Location(s): {FailedName} status change failed.";
                                }
                            }
                        }
                    }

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

                _logger.LogError($"AssetLocation - ChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }

        }

    }
}
