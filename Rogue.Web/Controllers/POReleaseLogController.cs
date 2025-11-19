using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Hosting;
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
    public class POReleaseLogController : Controller
    {
        private readonly ILogger<POReleaseLogController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IHostEnvironment _hostingEnvironment;

        public POReleaseLogController(ILogger<POReleaseLogController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IHostEnvironment hostingEnvironment)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// Displays the purchase order (PO) release log view with dynamic grid columns.
        /// </summary>
        /// <returns>
        /// The view for displaying the PO release log with dynamic columns. The columns are retrieved based on the grid name "POReleaseLog".
        /// </returns>
        /// <remarks>
        /// This method fetches the dynamic grid column configuration for the "POReleaseLog" grid from the API endpoint
        /// "Common/GetGridViewColumnDynamic". The response data, which contains the column configuration, is deserialized into a list of
        /// `GridViewColumnDynamicViewModel` objects and assigned to the `ViewBag.CloumnList`. If the API call fails or returns no data, the
        /// `ViewBag.CloumnList` is set to null. The view is then returned with this column configuration.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> POReleaseLog()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=POReleaseLog", tokenValue);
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
        /// Saves the dynamic grid column configuration for the PO Release Log grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save operation. If the list is empty, it returns a default response with data set to 0.
        /// </returns>
        /// <remarks>
        /// This method processes the list of columns provided in the <paramref name="columnList"/> parameter and saves the grid column
        /// configuration for the "POReleaseLog" grid. It uses the API endpoint "Common/SaveGridColumn" to post the data. The method checks
        /// if the list is empty; if so, it returns a response with data set to 0. If the save operation is successful (HTTP status 200 OK),
        /// it returns the response from the API. In case of an error, it logs the exception and returns the response object.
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
                agc.GridName = "POReleaseLog";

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
                _logger.LogError($"POReleaseLog - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the PO Release Log grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configuration for the "POReleaseLog" grid.
        /// If the API call is successful (HTTP status 200 OK) and data is returned, it will be included in the response.
        /// In case of an error, or if no data is returned, the response will still be returned, but the data may be null or empty.
        /// </returns>
        /// <remarks>
        /// This method fetches the current grid column configuration for the "POReleaseLog" grid from the API endpoint
        /// "Common/GetGridViewColumnDynamic". It uses the token retrieved from the user's claims to authenticate the API request.
        /// If the API call is successful and data is available, it returns the JSON response with the grid configuration.
        /// If an exception occurs during the process, it logs the error and returns the response object, potentially with an error message.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=POReleaseLog", tokenValue);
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
                _logger.LogError($"POReleaseLog - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of PO Release Log entries based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters, including pagination and sorting information.</param>
        /// <param name="SearchText">The text to filter the PO Release Log entries. If null or whitespace, no filtering will be applied.</param>
        /// <returns>
        /// A JSON result containing the paginated data for PO Release Log entries. 
        /// If the API call is successful (HTTP status 200 OK) and data is returned, it will be included in the response in the format of a `DataSourceResult` object with `Data` and `Total` properties.
        /// In case of an error or if no data is returned, the response will be `false` or contain an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint "PurchaseOrder/POReleaseLog" with the serialized search request model.
        /// The search request model includes the search text and data source request parameters.
        /// If the API call is successful and the response contains data, it is deserialized into a `ReleaseAndTransferLogViewModelData` object.
        /// The method then returns a `DataSourceResult` containing the data and total count of PO Release Log entries.
        /// If an exception occurs during the process, the error is logged, and an error response is returned.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> POReleaseLog([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("PurchaseOrder/POReleaseLog", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ReleaseAndTransferLogViewModelData objDataResponse = JsonConvert.DeserializeObject<ReleaseAndTransferLogViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"POReleasLog - POReleasLog  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of PO Release Numbers for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing PO Release Numbers.
        /// If the API call is successful (HTTP status 200 OK) and data is returned, it will be included in the response.
        /// If the response contains an error or no data is returned, the response will reflect the failure or empty result.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PurchaseOrder/POReleaseNumberFilter" with the authorization token.
        /// The API returns a list of PO Release Numbers, which is then deserialized into a list of `SelectListItem` objects.
        /// These items can be used for populating filter options in a user interface.
        /// If an exception occurs during the process, the error is logged, and an error response is returned.
        /// </remarks>
        public async Task<IActionResult> POReleaseNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POReleaseNumberFilter", tokenValue);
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
                _logger.LogError($"POReleaseLog - POReleaseNumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of PO Release User Names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing PO Release User Names.
        /// If the API call is successful (HTTP status 200 OK) and data is returned, it will be included in the response.
        /// If the response contains an error or no data is returned, the response will reflect the failure or empty result.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PurchaseOrder/POReleaseUserNameFilter" with the authorization token.
        /// The API returns a list of PO Release User Names, which is then deserialized into a list of `SelectListItem` objects.
        /// These items can be used for populating filter options in a user interface.
        /// If an exception occurs during the process, the error is logged, and an error response is returned.
        /// </remarks>
        public async Task<IActionResult> POReleaseUserNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POReleaseUserNameFilter", tokenValue);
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
                _logger.LogError($"POReleaseLog - POReleaseUserNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of PO Release GL Code Names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing PO Release GL Code Names.
        /// If the API call is successful (HTTP status 200 OK) and data is returned, it will be included in the response.
        /// If the response contains an error or no data is returned, the response will reflect the failure or empty result.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PurchaseOrder/POReleaseGLCodeNameFilter" with the authorization token.
        /// The API returns a list of PO Release GL Code Names, which is then deserialized into a list of `SelectListItem` objects.
        /// These items can be used for populating filter options in a user interface.
        /// If an exception occurs during the process, the error is logged, and an error response is returned.
        /// </remarks>
        public async Task<IActionResult> POReleaseGLCodeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POReleaseGLCodeNameFilter", tokenValue);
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
                _logger.LogError($"POReleaseLog - POReleaseGLCodeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of PO Release Hauler Names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing PO Release Hauler Names.
        /// If the API call is successful (HTTP status 200 OK) and data is returned, it will be included in the response.
        /// If the response contains an error or no data is returned, the response will reflect the failure or empty result.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PurchaseOrder/POReleaseHaulerNameFilter" with the authorization token.
        /// The API returns a list of PO Release Hauler Names, which is then deserialized into a list of `SelectListItem` objects.
        /// These items can be used for populating filter options in a user interface.
        /// If an exception occurs during the process, the error is logged, and an error response is returned.
        /// </remarks>
        public async Task<IActionResult> POReleaseHaulerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POReleaseHaulerNameFilter", tokenValue);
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
                _logger.LogError($"POReleaseLog - POReleaseHaulerNameFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
