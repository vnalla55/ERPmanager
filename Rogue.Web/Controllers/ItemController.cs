using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System;
using System.Linq;
using System.Threading.Tasks;
using Rogue.Common.Helper;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ItemController : Controller
    {
        private readonly ILogger<ItemController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ItemController(ILogger<ItemController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }
        /// <summary>
        /// Displays the index view for item codes, including dynamic grid view columns.
        /// </summary>
        /// <param name="isListlocation">
        /// An optional parameter indicating whether to display the list location view.
        /// </param>
        /// <returns>
        /// The view for displaying item codes, populated with dynamic grid column settings if the API call is successful.
        /// If the API call fails or no data is returned, the grid column list in the view will be set to null.
        /// </returns>
        /// <remarks>
        /// This method sets the <see cref="TempData"/> entry "IsListLocation" based on the provided parameter. It retrieves the token from the user's claims
        /// for authentication and sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the grid name "ItemCodes". The response is
        /// deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> objects, which is then assigned to the <see cref="ViewBag"/> for use in the view.
        /// In case of failure, the <see cref="ViewBag"/> entry for columns is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public IActionResult Index(string isListlocation)
        {
            TempData["IsListLocation"] = isListlocation;

            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Item", tokenValue);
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
        /// Saves or updates the grid column settings for the "ItemCodes" grid.
        /// </summary>
        /// <param name="columnList">
        /// A list of <see cref="GridColumn"/> objects representing the grid columns to be saved or updated.
        /// </param>
        /// <returns>
        /// A JSON result containing the status of the save or update operation. If the column list is empty, the response data will be set to 0.
        /// If the API call is successful, the response is returned as-is. If the API call fails, the response is still returned as-is with the error message.
        /// </returns>
        /// <remarks>
        /// This method first checks if the provided column list is empty. If so, it sets the response data to 0 and returns it. 
        /// Otherwise, it creates an instance of <see cref="AddGirdColumn"/> to hold the grid column list and grid name "ItemCodes". 
        /// It then serializes the object to JSON and sends it in a POST request to the API endpoint "Common/SaveGridColumn" using the user's authentication token.
        /// The response is logged in case of an exception. The method returns the JSON result of the API call, regardless of its success or failure.
        /// </remarks>
        public IActionResult SaveGridColumnDynamic(List<GridColumn> columnList)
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
                agc.GridName = "Item";

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(agc, Newtonsoft.Json.Formatting.Indented);
                response = _apiHelper.PostAsync("Common/SaveGridColumn", requestBody, tokenValue);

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
                _logger.LogError($"ItemCodes - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column settings for the "ItemCodes" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column settings. If the API call is successful and data is available, it returns the data as a JSON object.
        /// If the API call fails or no data is available, it still returns the response as a JSON object, which may include error information.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the grid name "ItemCodes" to fetch the grid column settings.
        /// The request includes the user's authentication token, which is retrieved from the claims.
        /// The response from the API is directly returned as JSON. In case of an exception, the error is logged and the response is returned as JSON with error details.
        /// </remarks>
        public IActionResult GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=Item", tokenValue);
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
                _logger.LogError($"Item - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of item codes based on the specified search criteria and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters used to fetch the item codes. This includes pagination and sorting information.</param>
        /// <param name="SearchText">The search text to filter the item codes. If null or empty, all item codes are returned.</param>
        /// <returns>
        /// A JSON result containing the item codes list and the total count of items. The result is formatted as a <see cref="DataSourceResult"/> which includes the data and the total count.
        /// If the API call fails or no data is available, it returns a boolean `false` indicating failure.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint "ItemCode/GetAllItemCode" with the search criteria and data source request parameters.
        /// The request includes the user's authentication token, retrieved from the claims. The response from the API is deserialized into an <see cref="ItemCodeListViewModelData"/> object.
        /// In case of an exception, an error message is logged and the response is returned as JSON with error details.
        /// </remarks>
        [HttpPost]
        public IActionResult GetAllItem([DataSourceRequest] DataSourceRequest request, string SearchText)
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
                response = _apiHelper.PostAsync("Item/GetAllItem", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemListViewModelData objDataResponse = JsonConvert.DeserializeObject<ItemListViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"Item - GetAllItem  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding a new item code. If successful, initializes the view model with default values for a new item code.
        /// </summary>
        /// <param name="isListlocation">A flag indicating whether to list locations. This is stored in TempData and used in the view to control display logic.</param>
        /// <returns>
        /// The view for adding an item code. If the API call succeeds and returns data, the view is populated with the returned <see cref="ItemViewModelData"/>.
        /// If the API call fails or no data is available, a new instance of <see cref="ItemViewModelData"/> with default settings is provided to the view.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "ItemCode/Add" to retrieve the initial data for the item code. The response is deserialized into an <see cref="ItemViewModelData"/>.
        /// The view is configured with additional properties for the view model (`IsCustomerRate` is set to `true`). If an exception occurs, an error is logged and an empty view model is returned.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public IActionResult AddItem(string isListlocation)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ItemViewModel itemViewModel = new ItemViewModel();

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                ViewBag.IsViewOnly = false;
                ViewBag.IsAddUpdateText = "Save";
                ApiResponseModel response = _apiHelper.GetAsync("Item/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    itemViewModel = JsonConvert.DeserializeObject<ItemViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    //itemViewModel.AttachToCustomerRate = true;  //new code Added
                    //itemCodeViewModel.IsAttachItemToEmployeeTitle = true; //new code Added
                    //return View(itemViewModel);
                }
                //else
                //{
                //ViewBag.IsViewOnly = false;
                //ViewBag.IsAddUpdateText = "Save";
                //itemViewModel.AttachToCustomerRate = true; //new code Added
                //itemCodeViewModel.IsAttachItemToEmployeeTitle = true; //new code Added
                return View(itemViewModel);
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError($"Items - AddItem  {ex.Message}");
                return View(new ItemViewModel());
            }
        }

        /// <summary>
        /// Saves or updates an item code based on the provided view model.
        /// </summary>
        /// <param name="request">
        /// An instance of <see cref="ItemViewModel"/> that contains the data to be saved or updated.
        /// </param>
        /// <returns>
        /// Returns a JSON response indicating the result of the save or update operation. 
        /// If the operation is successful and the response contains data, the JSON response will include that data. 
        /// In case of an error, a JSON response with an error message and status code is returned.
        /// </returns>
        public IActionResult SaveOrUpdate(ItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = _apiHelper.PostAsync("Item/Save", requestBody, tokenValue);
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

                _logger.LogError($"Item - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Edits an item based on the provided item code ID and location list flag.
        /// </summary>
        /// <param name="Id">
        /// The unique identifier of the item to be edited.
        /// </param>
        /// <param name="isListlocation">
        /// A flag indicating whether the location is a list location or not. 
        /// This value is used to determine how the data is handled or displayed.
        /// </param>
        /// <returns>
        /// Returns an IActionResult that renders the view for editing an item code if successful, or null if not. 
        /// In case of an error, returns a JSON response with an error message and status code.
        /// </returns>
        [ValidateUserPermission("Update")]
        public IActionResult Edit(string Id, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.GetAsync("Item/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ItemViewModel itemViewModel = JsonConvert.DeserializeObject<ItemViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";

                    return View("AddItem", itemViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                ViewBag.IsAddUpdateText = "Update";
                _logger.LogError($"Item - Edit  {ex.Message}");
                return Json(response);
            }
        }
        /// <summary>
        /// Deletes a specificItem based on the provided ID.
        /// </summary>
        /// <param name="itemIds">The List of IDs of the Items to be deleted.</param>
        /// <returns>A JSON result indicating the success or failure of the deletion operation.
        /// <br>If the operation is successful, it returns the response from the deletion request.</br>
        /// <br>If an exception occurs, it will log the error and return a JSON response indicating an internal server error.</br>
        /// </returns>
        [ValidateUserPermission("Delete")]
        public IActionResult Delete(List<Guid> itemIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var serializedIds = JsonConvert.SerializeObject(itemIds);
                response = _apiHelper.DeleteAsync("Item/DeleteItems?ids=" + serializedIds, tokenValue);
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"Item - Delete  {ex}");
                return Json(response);
            }
        }
        [ValidateUserPermission("Delete")]
        public IActionResult AllDelete(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(ids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.PostAsync("Item/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"ItemCodes - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> GetPriceCostInfoAsync(
        [DataSourceRequest] DataSourceRequest request,
        Guid ItemCodeId,
        List<ItemPriceCostInfoViewModel> PriceCostInfoList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {


                // Construct request model
                var searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                };

                var payload = new
                {
                    ItemCodeId,
                    SearchRequest = searchRequest,
                    PriceCostInfoList
                };

                // Retrieve token
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                if (string.IsNullOrEmpty(tokenValue))
                    return Json(new { success = false, message = "Unauthorized access." });

                // Serialize payload
                string requestBody = JsonConvert.SerializeObject(payload, Formatting.Indented);

                // Make API call
                response = _apiHelper.PostAsync("Item/GetPriceCostInfo", requestBody, tokenValue);

                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var objDataResponse = JsonConvert.DeserializeObject<ItemPriceCostInfoViewModelData>(response.Data.ToString(),
                        new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All });

                    var result = new DataSourceResult
                    {
                        Data = objDataResponse.Data,
                        Total = objDataResponse.Total
                    };

                    return Json(result);
                }

                // Handle API failure
                return Json(new { success = false, message = "API response error." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - GetPriceCostInfo: {ex}");
                return Json(new { success = false, message = ex.Message });
            }
        }


        public async Task<IActionResult> GetCustomerPriceSheetAsync(
     [DataSourceRequest] DataSourceRequest request,
     Guid ItemCodeId,
     List<CustomerPriceSheetDetailViewModel> CustomerPriceSheet)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {


                // Construct request model
                var searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                };

                var payload = new
                {
                    ItemCodeId,
                    SearchRequest = searchRequest,
                    CustomerPriceSheet
                };

                // Retrieve token
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                if (string.IsNullOrEmpty(tokenValue))
                    return Json(new { success = false, message = "Unauthorized access." });

                // Serialize payload
                string requestBody = JsonConvert.SerializeObject(payload, Formatting.Indented);

                // Make API call
                response = _apiHelper.PostAsync("Item/GetCustomerPriceSheet", requestBody, tokenValue);

                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    var objDataResponse = JsonConvert.DeserializeObject<CustomerPriceSheetDetailViewModelData>(response.Data.ToString(),
                        new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All });

                    var result = new DataSourceResult
                    {
                        Data = objDataResponse.Data,
                        Total = objDataResponse.Total
                    };

                    return Json(result);
                }

                // Handle API failure
                return Json(new { success = false, message = "API response error." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - GetCustomerPriceSheet: {ex}");
                return Json(new { success = false, message = ex.Message });
            }
        }


        public IActionResult CustomerPriceCostDuplicateCheck(Guid id, Guid uOMForCustomerAndVendorId, Guid itemCodeId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.GetAsync("Item/CustomerPriceCostDuplicateCheck?id=" + id + "&uOMForCustomerAndVendorId=" + uOMForCustomerAndVendorId + "&itemCodeId=" + itemCodeId + "&customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                ViewBag.IsAddUpdateText = "Update";
                _logger.LogError($"Item - CustomerPriceCostDuplicateCheck  {ex.Message}");
                return Json(response);
            }
        }
        public IActionResult ItemPriceConstDuplicateCheck(Guid ItemCodeId, long VendorId, Guid uOMForCustomerAndVendorId, long PriceCostInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.GetAsync("Item/ItemPriceConstDuplicateCheck?ItemCodeId=" + ItemCodeId + "&VendorId=" + VendorId + "&UOMforCustomerAndVendorId=" + uOMForCustomerAndVendorId + "&PriceCostInfoId=" + PriceCostInfoId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                ViewBag.IsAddUpdateText = "Update";
                _logger.LogError($"Item - ItemPriceConstDuplicateCheck  {ex.Message}");
                return Json(response);
            }
        }
    }
}
