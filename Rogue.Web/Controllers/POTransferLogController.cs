using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Hosting;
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
    public class POTransferLogController : Controller
    {
        private readonly ILogger<POTransferLogController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IHostEnvironment _hostingEnvironment;

        public POTransferLogController(ILogger<POTransferLogController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IHostEnvironment hostingEnvironment)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// Displays the PO Transfer Log view with dynamically configured grid columns.
        /// </summary>
        /// <returns>
        /// The view result for the PO Transfer Log page, with the grid columns configured according to the dynamic settings retrieved from the API.
        /// If the API call is successful (HTTP status 200 OK) and data is returned, the grid columns are set in `ViewBag.CloumnList`.
        /// If the API call fails or no data is returned, `ViewBag.CloumnList` is set to null.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic?gridName=POTransferLog" to fetch the dynamic grid column settings for the PO Transfer Log.
        /// The response data is deserialized into a list of `GridViewColumnDynamicViewModel` objects and assigned to `ViewBag.CloumnList`.
        /// This allows the view to render the grid with the specified columns.
        /// If an exception occurs during the process, the error is logged, and `ViewBag.CloumnList` is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> POTransferLog()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=POTransferLog", tokenValue);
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
        /// Saves the dynamically configured grid columns for the PO Transfer Log.
        /// </summary>
        /// <param name="columnList">A list of `GridColumn` objects representing the grid columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. 
        /// If the `columnList` is empty, the response data will be set to 0. 
        /// Otherwise, the response will contain the result of the API call. 
        /// If the API call is successful (HTTP status 200 OK), it will return the response from the API.
        /// If the API call fails, it will return the error response from the API.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint "Common/SaveGridColumn" with the serialized `AddGirdColumn` object, which includes the grid columns and the grid name "POTransferLog".
        /// The authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the result is returned as a JSON response.
        /// If an exception occurs during the process, the error is logged, and an error response is returned with the exception message.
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
                agc.GridName = "POTransferLog";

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
                _logger.LogError($"POTransferLog - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamically configured grid columns for the PO Transfer Log.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configuration for the PO Transfer Log.
        /// If the API call is successful (HTTP status 200 OK) and the response contains data, it will be returned as JSON.
        /// If the API call fails or the response data is null, the error response from the API will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the query parameter `gridName` set to "POTransferLog".
        /// The authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the result is returned as a JSON response.
        /// If an exception occurs during the process, the error is logged, and an error response is returned with the exception message.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=POTransferLog", tokenValue);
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
                _logger.LogError($"POTransferLog - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the PO Transfer Log data based on the provided search criteria and pagination request.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">The search text used to filter the results.</param>
        /// <returns>
        /// A JSON result containing the data for the PO Transfer Log.
        /// If the API call is successful (HTTP status 200 OK) and the response contains data, it will be returned as a JSON object containing the data and total count.
        /// If the API call fails or the response data is null, a JSON result indicating failure will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint "PurchaseOrder/POTransferLog" with the search criteria and pagination information serialized as JSON in the request body.
        /// The authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the result is deserialized into a `ReleaseAndTransferLogViewModelData` object,
        /// and the data along with the total count is returned as a `DataSourceResult` JSON object.
        /// If an exception occurs during the process, the error is logged, and an error response is returned with the exception message.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> POTransferLog([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PurchaseOrder/POTransferLog", requestBody, tokenValue);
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

                _logger.LogError($"POTransferLog - POTransferLog  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves a list of approved status options, excluding the "Draft" status.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `EnumModel` objects representing the approved status options.
        /// Each `EnumModel` object includes a `Value` (integer representation of the enum) and a `Name` (string representation of the enum).
        /// </returns>
        /// <remarks>
        /// This method constructs a list of `EnumModel` objects from the `ApprovedStatusEnum` enum, filtering out the "Draft" status.
        /// The list is then returned as a JSON result.
        /// The `EnumModel` class is expected to have `Value` and `Name` properties to represent the enum values and names, respectively.
        /// </remarks>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Changes the approve or reject status of a PO transfer and optionally provides a rejection reason.
        /// </summary>
        /// <param name="id">The unique identifier of the PO transfer record to update.</param>
        /// <param name="status">The new approval status to set for the PO transfer. This value corresponds to an enum representing the status.</param>
        /// <param name="reason">An optional reason for rejection, if the status indicates rejection. This parameter can be left empty if not applicable.</param>
        /// <returns>
        /// A JSON result containing the response from the API call.
        /// If the API call is successful (HTTP status 200 OK), the response will indicate the success or failure of the operation.
        /// If an exception occurs during the process, an error response with the exception message will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint "PurchaseOrder/ChangeApprovedStatusPOTransfer" with a request body containing the ID, status, and rejection reason (if provided).
        /// The request body is serialized into JSON format, and an authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the response is returned as JSON.
        /// If an exception occurs during the API call, it is logged, and an error response with the exception message is returned.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ChangeApprovedStatusPOTransfer(Guid id, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                POTransferApproveRejectViewModel approveRejectViewModel = new POTransferApproveRejectViewModel
                {
                    Id = id,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PurchaseOrder/ChangeApprovedStatusPOTransfer", requestBody, tokenValue);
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
                _logger.LogError($"POTransferLog - ChangeApprovedStatusPOTransfer  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of PO Transfer numbers for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing PO Transfer numbers.
        /// Each `SelectListItem` object includes a `Value` (the PO Transfer number) and a `Text` (display name).
        /// If the API call is successful (HTTP status 200 OK) and the response contains data, it will be returned as JSON.
        /// If the API call fails or the response data is null, the error response from the API will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PurchaseOrder/POTransferNumberFilter".
        /// The authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the result is deserialized into a list of `SelectListItem` objects and returned as JSON.
        /// If an exception occurs during the process, the error is logged, and an error response is returned with the exception message.
        /// </remarks>
        public async Task<IActionResult> POTransferNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POTransferNumberFilter", tokenValue);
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
                _logger.LogError($"POTransferLog - POTransferNumberFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of PO Transfer numbers for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing PO Transfer numbers.
        /// Each `SelectListItem` object includes a `Value` (the PO Transfer number) and a `Text` (display name).
        /// If the API call is successful (HTTP status 200 OK) and the response contains data, it will be returned as JSON.
        /// If the API call fails or the response data is null, the error response from the API will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PurchaseOrder/POTransferNumberFilter".
        /// The authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the result is deserialized into a list of `SelectListItem` objects and returned as JSON.
        /// If an exception occurs during the process, the error is logged, and an error response is returned with the exception message.
        /// </remarks>
        public async Task<IActionResult> POTransferUserNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POTransferUserNameFilter", tokenValue);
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
                _logger.LogError($"POTransferLog - POTransferUserNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of PO Transfer receipt names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing PO Transfer receipt names.
        /// Each `SelectListItem` object includes a `Value` (the receipt name) and a `Text` (display name).
        /// If the API call is successful (HTTP status 200 OK) and the response contains data, it will be returned as JSON.
        /// If the API call fails or the response data is null, the error response from the API will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PurchaseOrder/POTransferReceiptNameFilter".
        /// The authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the result is deserialized into a list of `SelectListItem` objects and returned as JSON.
        /// If an exception occurs during the process, the error is logged, and an error response is returned with the exception message.
        /// </remarks>
        public async Task<IActionResult> POTransferReceiptNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POTransferReceiptNameFilter", tokenValue);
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
                _logger.LogError($"POTransferLog - POTransferReceiptNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of PO Transfer billing types for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing PO Transfer billing types.
        /// Each `SelectListItem` object includes a `Value` (the billing type) and a `Text` (display name).
        /// If the API call is successful (HTTP status 200 OK) and the response contains data, it will be returned as JSON.
        /// If the API call fails or the response data is null, the error response from the API will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PurchaseOrder/POTransferBillingTypeFilter".
        /// The authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the result is deserialized into a list of `SelectListItem` objects and returned as JSON.
        /// If an exception occurs during the process, the error is logged, and an error response is returned with the exception message.
        /// </remarks>
        public async Task<IActionResult> POTransferBillingTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POTransferBillingTypeFilter", tokenValue);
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
                _logger.LogError($"POTransferLog - POTransferBillingTypeFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of PO Transfer project names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects representing PO Transfer project names.
        /// Each `SelectListItem` object includes a `Value` (the project name) and a `Text` (display name).
        /// If the API call is successful (HTTP status 200 OK) and the response contains data, it will be returned as JSON.
        /// If the API call fails or the response data is null, the error response from the API will be returned.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "PurchaseOrder/POTransferProjectNameFilter".
        /// The authorization token is included in the request headers.
        /// If the API call is successful and returns a status code of 200 OK, the result is deserialized into a list of `SelectListItem` objects and returned as JSON.
        /// If an exception occurs during the process, the error is logged, and an error response is returned with the exception message.
        /// </remarks>
        public async Task<IActionResult> POTransferProjectNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PurchaseOrder/POTransferProjectNameFilter", tokenValue);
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
                _logger.LogError($"POTransferLog - POTransferProjectNameFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
