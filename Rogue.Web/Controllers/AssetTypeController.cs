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
    public class AssetTypeController : Controller
    {
        private readonly ILogger<AssetTypeController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public AssetTypeController(ILogger<AssetTypeController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and displays the grid view columns for the "AssetType" grid view.
        /// </summary>
        /// <returns>
        /// The view containing the grid view columns for "AssetType".
        /// If the operation is successful and data is retrieved, the view will be populated with column information.
        /// If there is no data or if the operation fails, the view will still be returned but without column data.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to fetch the dynamic columns for the "AssetType" grid view.
        /// The columns are then deserialized and assigned to the `ViewBag.CloumnList` property for use in the view.
        /// In case of a failure to fetch the data, `ViewBag.CloumnList` is set to null, but the view is returned regardless.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AssetType", tokenValue);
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
        /// Saves the dynamic grid columns for the "AssetType" grid view.
        /// </summary>
        /// <param name="columnList">The list of grid columns to be saved.</param>
        /// <returns>
        /// A JSON response indicating the result of the save operation.
        /// If the column list is empty, a response with a data value of 0 is returned.
        /// Otherwise, the method attempts to save the grid columns and returns the API response.
        /// </returns>
        /// <remarks>
        /// This method constructs a request model with the provided column list and the grid name "AssetType".
        /// It sends a POST request to the API to save the grid columns. 
        /// If the operation is successful, it returns the API response as JSON.
        /// In case of an error, the method logs the error and returns the API response with the error details.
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
                agc.GridName = "AssetType";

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
                _logger.LogError($"AssetType - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid columns for the "AssetType" grid view.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column information.
        /// If the operation is successful, the response will include the grid columns for "AssetType".
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch dynamic grid columns based on the grid name "AssetType".
        /// In case of an exception, the method logs the error and returns the API response with error details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AssetType", tokenValue);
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
                _logger.LogError($"AssetType - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all asset types based on the specified search criteria and data source request.
        /// </summary>
        /// <param name="request">The data source request containing filtering, sorting, and paging options.</param>
        /// <param name="SearchText">Optional search text to filter asset types.</param>
        /// <returns>
        /// A JSON response containing a data source result with the filtered list of asset types.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to retrieve a list of asset types from the "AssetCategory" API endpoint.
        /// The request includes search criteria and data source request parameters.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllAssetType([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("AssetCategory/GetAllAssetCategory", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetCategoryViewModelData objDataResponse = JsonConvert.DeserializeObject<AssetCategoryViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"AssetType - GetAllAssetType  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Prepares the view for adding a new asset type.
        /// </summary>
        /// <returns>
        /// A partial view with the asset type form pre-filled with necessary data for adding a new asset type.
        /// If the operation fails, returns an empty form in the partial view.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the "AssetCategory/Add" API endpoint to retrieve the initial data for adding a new asset type.
        /// The method prepares the view by setting up necessary view data such as "IsViewOnly" and "IsAddUpdateText".
        /// In case of an exception, the method logs the error and returns an empty form in the partial view.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddAssetType()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AssetCategory/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetCategoryViewModel assetCategoryView = JsonConvert.DeserializeObject<AssetCategoryViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return PartialView("_AddAssetType", assetCategoryView);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return PartialView("_AddAssetType", new AssetCategoryViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetType - AddAssetType  {ex.Message}");
                return PartialView("_AddAssetType", new AssetCategoryViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an asset category based on the provided data.
        /// </summary>
        /// <param name="request">The <see cref="AssetCategoryViewModel"/> asset category view model containing the details to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the save or update operation.
        /// If successful, the response contains the updated asset category data.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the "AssetCategory/Save" API endpoint with the asset category data.
        /// The data is serialized into JSON format and sent along with the request.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(AssetCategoryViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("AssetCategory/Save", requestBody, tokenValue);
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

                _logger.LogError($"AssetType - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of an asset type for editing based on the provided asset type ID.
        /// </summary>
        /// <param name="assetTypeId">The unique identifier of the asset type to be edited.</param>
        /// <returns>
        /// A partial view containing the asset type details to be edited.
        /// If the operation is successful, the view is populated with the existing data of the asset type.
        /// If the operation fails, returns an empty asset category view model or an error message in JSON format.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "AssetCategory/Edit" API endpoint with the specified asset type ID.
        /// The response is deserialized into an asset category view model and passed to the partial view for editing.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string assetTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AssetCategory/Edit?assetCategoryId=" + assetTypeId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AssetCategoryViewModel assetCategoryViewModel = JsonConvert.DeserializeObject<AssetCategoryViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return PartialView("_AddAssetType", assetCategoryViewModel);
                }
                return PartialView("_AddAssetType", new AssetCategoryViewModel());
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"AssetType - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an asset type based on the provided asset type ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the asset type to be deleted.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the deletion operation.
        /// If the operation is successful, the response includes the status of the deletion.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the "AssetCategory/Delete" API endpoint with the specified asset type ID.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("AssetCategory/Delete?assetCategoryId=" + Id, tokenValue);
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

                _logger.LogError($"AssetType - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of asset categories for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of select list items representing the available asset categories.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "Common/AssetCategoryListFilter" API endpoint to fetch the asset category list.
        /// The method converts the API response into a list of select list items for use in filtering.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        public async Task<IActionResult> AssetCategoryListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/AssetCategoryListFilter", tokenValue);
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
                _logger.LogError($"AssetType - AssetCategoryListFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item categories for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of select list items representing the available item categories.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "Common/ItemCategoryListFilter" API endpoint to fetch the item category list.
        /// The method converts the API response into a list of select list items for use in filtering.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        public async Task<IActionResult> ItemCategoryListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/ItemCategoryListFilter", tokenValue);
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
                _logger.LogError($"AssetType - ItemCategoryListFilter  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> ChangeApprovedStatus(List<Guid> atIdS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = atIdS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("AssetCategory/ChangeApprovedStatus", requestBody, tokenValue);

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
                                response.Message = $"Asset Category(s): {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"Asset Category(s): {ApprovedName} status change failed. Reason: {jtAmodal.FirstOrDefault().Message}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Some approved, some failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Asset Category(s): {ApprovedName} status changed to {statusText} successfully. And Asset Category(s): {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Asset Category(s): {FailedName} status change failed.";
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

                _logger.LogError($"AseetType - ChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }

        }

    }
}
