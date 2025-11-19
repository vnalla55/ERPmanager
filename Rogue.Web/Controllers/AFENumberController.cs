using ClosedXML.Excel;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Rogue.Common.Enums;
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
    public class AFENumberController : Controller
    {
        private readonly ILogger<AFENumberController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public AFENumberController(ILogger<AFENumberController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the main view for the AFENumber grid, with dynamic column configuration based on user permissions and the `isListlocation` parameter.
        /// </summary>
        /// <param name="isListlocation">A string indicating whether the view should display list location details. This value is stored in `TempData` for use in the view.</param>
        /// <remarks>
        /// This method retrieves the dynamic grid column configuration from an API based on the grid name "AFENumber". 
        /// The column configuration is stored in the `ViewBag.CloumnList` for use in the view. If the API response is successful and contains data, it is deserialized and assigned to `ViewBag.CloumnList`. 
        /// Otherwise, `ViewBag.CloumnList` is set to null.
        /// </remarks>
        /// <returns>
        /// A view displaying the grid for "AFENumber" with dynamically configured columns.
        /// </returns>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation)
        {
            ViewBag.Tab = "Open";
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AFENumber", tokenValue);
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

        [ValidateUserPermission("View")]
        public async Task<IActionResult> ClosedAFENumbers(string isListlocation)
        {
            ViewBag.Tab = "Closed"; // this activates the "Closed AFEs" tab
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AFENumber", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(
                    response.Data.ToString(),
                    new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All }
                );
                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }

            return View("ClosedAFENumbers"); // reuse the same Index.cshtml view
        }

        /// <summary>
        /// Saves the grid column configuration dynamically for the "AFENumber" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved for the "AFENumber" grid.</param>
        /// <remarks>
        /// This method checks if the <paramref name="columnList"/> is empty. If it is, it returns a response with data set to 0. 
        /// Otherwise, it creates an instance of <see cref="AddGirdColumn"/> with the specified column list and grid name "AFENumber". 
        /// It then serializes this object to JSON and sends it to the API to save the column configuration. 
        /// The method handles exceptions by logging the error and returning a JSON response with the error details.
        /// </remarks>
        /// <returns>
        /// A JSON result containing the API response with the outcome of the save operation. 
        /// If successful, it returns the response from the API; otherwise, it returns a JSON response with the error details.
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

                AddGirdColumn agc = new AddGirdColumn
                {
                    GridColumn = columnList,
                    GridName = "AFENumber"
                };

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
                _logger.LogError($"AFENumber - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration dynamically for the "AFENumber" grid.
        /// </summary>
        /// <remarks>
        /// This method makes an asynchronous request to retrieve the current grid column configuration for the "AFENumber" grid.
        /// It uses the authentication token obtained from the current user's claims to access the API. 
        /// If the request is successful and data is returned, it is sent back as a JSON response. 
        /// If the request fails or no data is returned, the method still returns the JSON response indicating the failure.
        /// </remarks>
        /// <returns>
        /// A JSON result containing the API response with the current grid column configuration. 
        /// If successful, it returns the data from the API; otherwise, it returns the response indicating the issue.
        /// </returns>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AFENumber", tokenValue);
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
                _logger.LogError($"AFENumber - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of AFENumbers based on the provided search text and data source request parameters.
        /// </summary>
        /// <param name="request">The data source request parameters, such as paging and sorting information.</param>
        /// <param name="SearchText">The text used to filter the AFENumbers. If null or empty, no filtering is applied.</param>
        /// <remarks>
        /// This method constructs a search request model with the provided search text and data source request parameters. 
        /// It then serializes this model to JSON and sends it in a POST request to the API endpoint for retrieving AFENumbers. 
        /// If the API call is successful and returns data, the method deserializes this data into an `AFENumberViewModelData` object, 
        /// which is then used to create a `DataSourceResult` containing the data and total count for the grid.
        /// If the API call fails or returns no data, the method returns a JSON result indicating failure.
        /// </remarks>
        /// <returns>
        /// A JSON result containing a `DataSourceResult` with the data and total count if successful, or a boolean false if the request fails.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> GetAllAFENumber([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ViewBag.Tab = "Open";
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("AFENumber/GetAllAFENumbers", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AFENumberViewModelData objDataResponse = JsonConvert.DeserializeObject<AFENumberViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"AFENumberController - GetAllAFENumber  {ex.Message}");
                return Json(response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetAllClosedAFENumbers([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ViewBag.Tab = "Closed";
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request)
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("AFENumber/GetAllClosedAFENumbers", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AFENumberViewModelData objDataResponse = JsonConvert.DeserializeObject<AFENumberViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"AFENumberController - GetAllClosedAFENumbers  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new AFENumber. If the view is requested from a list location, it is indicated in the TempData.
        /// </summary>
        /// <param name="isListlocation">A flag indicating if the view is requested from a list location. This is stored in TempData for further use.</param>
        /// <remarks>
        /// This method retrieves an AFENumber view model from the API, and based on the API response, initializes the view for adding a new AFENumber.
        /// If the API call is successful, it populates the view model and sets the `ViewBag` properties to indicate that the view is for adding a new entry.
        /// If the API call fails or returns no data, it initializes a new `AFENumberViewModel` for the view.
        /// </remarks>
        /// <returns>
        /// The view for adding an AFENumber, populated with the view model data. If an exception occurs, it logs the error and returns an empty view model.
        /// </returns>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddAFENumbers(string isListlocation)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AFENumber/Add", tokenValue);

                AFENumberViewModel AFENumberViewModel;

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AFENumberViewModel = JsonConvert.DeserializeObject<AFENumberViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    // Inject defaults for Add Mode
                    if (AFENumberViewModel.AFENumberId == Guid.Empty)
                    {
                        AFENumberViewModel.EnableServiceItems = true;
                        AFENumberViewModel.MinimumRequiredImages = true;
                    }
                }
                else
                {
                    AFENumberViewModel = new AFENumberViewModel
                    {
                        EnableServiceItems = true,
                        MinimumRequiredImages = true
                    };
                }

                ViewBag.IsViewOnly = false;
                ViewBag.IsAddUpdateText = "Add";
                return View(AFENumberViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController - AddAFENumbers  {ex.Message}");

                var fallbackModel = new AFENumberViewModel
                {
                    EnableServiceItems = true,
                    MinimumRequiredImages = true
                };

                ViewBag.IsViewOnly = false;
                return View(fallbackModel);
            }
        }

        /// <summary>
        /// Saves or updates an AFENumber entry based on the provided view model data.
        /// </summary>
        /// <param name="request">The <see cref="AFENumberViewModel"/> view model containing the AFENumber data to be saved or updated.</param>
        /// <remarks>
        /// This method serializes the provided view model into a JSON string and sends it to the API for processing. 
        /// The API endpoint `AFENumber/Save` is called to perform the save or update operation.
        /// The method returns a JSON response indicating the result of the operation. 
        /// If an error occurs during the operation, it logs the error and returns an internal server error response.
        /// </remarks>
        /// <returns>
        /// A JSON response indicating the success or failure of the save or update operation. 
        /// The response contains the status code and any relevant data or error messages.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(AFENumberViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("AFENumber/Save", requestBody, tokenValue);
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
                _logger.LogError($"AFENumber - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of an AFENumber entry for editing and prepares the view with the relevant data.
        /// </summary>
        /// <param name="afeid">The unique identifier of the AFENumber entry to be edited.</param>
        /// <param name="isListlocation">A flag indicating whether the operation is related to a specific list location.</param>
        /// <param name="IsViewOnly">A boolean flag indicating whether the view should be in read-only mode. Defaults to false.</param>
        /// <remarks>
        /// This method fetches the details of an AFENumber entry based on the provided ID and prepares the view for editing. 
        /// It sets the `ViewBag.IsViewOnly` flag based on the `IsViewOnly` parameter to control whether the view is editable or read-only.
        /// The view is then returned with the data from the API response. If the data is not found, or an error occurs, it logs the error 
        /// and returns a JSON response with the error details.
        /// </remarks>
        /// <returns>
        /// A view containing the details of the AFENumber entry to be edited. 
        /// If the data is not found, it returns null. In case of an exception, it returns a JSON response indicating the error.
        /// </returns>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string afeid, string isListlocation, bool IsViewOnly = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AFENumber/Edit?afeNumberId=" + afeid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AFENumberViewModel AFENumberViewModel = JsonConvert.DeserializeObject<AFENumberViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (IsViewOnly)
                        ViewBag.IsViewOnly = true;
                    else
                        ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddAFENumbers", AFENumberViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"AFENumber - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of an AFENumber entry for viewing and prepares the view with the relevant data.
        /// </summary>
        /// <param name="afeid">The unique identifier of the AFENumber entry to be viewed.</param>
        /// <param name="isListlocation">A flag indicating whether the operation is related to a specific list location.</param>
        /// <remarks>
        /// This method fetches the details of an AFENumber entry based on the provided ID and prepares the view for detailed viewing.
        /// The view is then returned with the data from the API response. If the data is not found, it returns null.
        /// In case of an exception, it logs the error and returns a JSON response indicating the error.
        /// </remarks>
        /// <returns>
        /// A view containing the details of the AFENumber entry to be viewed. 
        /// If the data is not found, it returns null. In case of an exception, it returns a JSON response indicating the error.
        /// </returns>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(string afeid, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AFENumber/Edit?afeNumberId=" + afeid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AFENumberViewModel AFENumberViewModel = JsonConvert.DeserializeObject<AFENumberViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("Views", AFENumberViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"AFENumber - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Changes the approved or reject  status of an AFENumber entry based on the provided ID and status.
        /// </summary>
        /// <param name="afeid">The unique identifier of the AFENumber entry whose approval status is to be changed.</param>
        /// <param name="approvedStatus">The new approval status to set for the AFENumber entry. Typically, this would be an integer representing different status values.</param>
        /// <remarks>
        /// This method sends a request to update the approval status of the specified AFENumber entry. The status is updated based on the provided `approvedStatus` value.
        /// If the request is successful, it returns a JSON response with the result. If the request fails or an exception occurs, it returns a JSON response with the error details.
        /// </remarks>
        /// <returns>
        /// A JSON response indicating the result of the approval status change operation. In case of an error, the JSON response contains error details.
        /// </returns>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ChangeApprovedStatus(string afeid, int approvedStatus)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("AFENumber/ChangeApprovedStatus?afeNumberId=" + afeid + "&approvedStatus=" + approvedStatus, "", tokenValue);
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
                response.Message = ex.Message;

                _logger.LogError($"AFENumber - ChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects an AFENumber entry based on the provided ID, status, and optional reason.
        /// </summary>
        /// <param name="id">The unique identifier of the AFENumber entry to be approved or rejected.</param>
        /// <param name="status">The approval status to set. This typically represents different status values such as approved or rejected.</param>
        /// <param name="reason">An optional reason for rejection if the status is set to rejected. Defaults to an empty string if not provided.</param>
        /// <remarks>
        /// This method creates an `ApproveRejectViewModel` with the provided parameters and sends a request to update the approval status of the specified AFENumber entry.
        /// The request body is serialized to JSON and sent to the server. The method returns a JSON response indicating the result of the operation.
        /// If the request is successful, it returns a JSON response with the result. In case of failure or an exception, it returns a JSON response with the error details.
        /// </remarks>
        /// <returns>
        /// A JSON response indicating the result of the approval or rejection operation. Includes error details if applicable.
        /// </returns>
        public async Task<IActionResult> AFEApproveReject(List<Guid> afeIdS, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = afeIdS,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("AFENumber/ChangeApprovedStatus", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    string statusText = status == 2 ? ApprovedStatusEnum.Approved.ToString() : status == 3 ? ApprovedStatusEnum.Rejected.ToString() : status == 1 ? ApprovedStatusEnum.Pending.ToString() : ApprovedStatusEnum.Draft.ToString();

                    List<JTApprovedModel> jtAmodal = JsonConvert.DeserializeObject<List<JTApprovedModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    if (jtAmodal.All(r => r.Status == 1)) // All Succeeded
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.OK;
                        response.Message = $"AFE(s): {ApprovedName} status changed to {statusText} successfully.";
                    }
                    else if (jtAmodal.All(r => r.Status == 3)) // All Failed
                    {
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.FailedDependency;
                        response.Message = $"AFE(s): {FailedName} status change failed. Reason: {jtAmodal.FirstOrDefault()?.Message ?? "No message available"}";
                    }
                    else if (jtAmodal.Any(r => r.Status == 3)) // Some Failed
                    {
                        var ApprovedName = string.Join(",", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name));
                        var FailedName = string.Join(",", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name));
                        response.Code = (int)HttpStatusCode.Ambiguous;

                        if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"AFE(s): {ApprovedName} status changed to {statusText} successfully. " +
                                               $"AFE(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(FailedName))
                        {
                            response.Message = $"AFE(s): {FailedName} status change failed.";
                        }
                        else if (!string.IsNullOrEmpty(ApprovedName))
                        {
                            response.Message = $"AFE(s): {ApprovedName} status changed to {statusText} successfully.";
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
                _logger.LogError($"AFENumber - AFEApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of lease locations based on the provided customer ID and returns it as a dropdown list.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer for whom the lease locations are being retrieved.</param>
        /// <remarks>
        /// This method sends a request to the server to get lease locations associated with the specified customer ID.
        /// It deserializes the server response into a list of `SelectListItem` objects, which are used to populate a dropdown list.
        /// The method returns a JSON response containing the list of lease locations or an error message if the request fails.
        /// </remarks>
        /// <returns>
        /// A JSON response containing the list of lease locations for the specified customer, or an error message if the request fails.
        /// </returns>
        public async Task<IActionResult> LeaseLocationDdl(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/FillLeaseLocation?customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    response.Data = data;
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumber - LeaseLocationDdl  {ex.Message}");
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

        /// <summary>
        /// Retrieves a list of AFE options.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "AFENumber/GetAllJTAFE" endpoint to fetch all available AFE options.
        /// It deserializes the response data into a list of `SelectListItem` objects and returns it as a JSON response.
        /// </remarks>
        /// <returns>
        /// A JSON response containing a list of AFE options as `SelectListItem` objects.
        /// If an error occurs, it returns a JSON response with an error code and message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> AFEFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AFENumber/GetAllJTAFE", tokenValue);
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
                _logger.LogError($"AFENumber - AFEFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of lease locations.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "AFENumber/GetAllLeaseLocsList" endpoint to fetch all available lease locations.
        /// It deserializes the response data into a list of `SelectListItem` objects and returns it as a JSON response.
        /// </remarks>
        /// <returns>
        /// A JSON response containing a list of lease locations as `SelectListItem` objects.
        /// If an error occurs, it returns a JSON response with an error code and message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> LeaseLocFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AFENumber/GetAllLeaseLocsList", tokenValue);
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
                _logger.LogError($"AFENumber - LeaseLocFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of customers.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "AFENumber/GetAllCustomersList" endpoint to fetch all available customers.
        /// It deserializes the response data into a list of `SelectListItem` objects and returns it as a JSON response.
        /// </remarks>
        /// <returns>
        /// A JSON response containing a list of customers as `SelectListItem` objects.
        /// If an error occurs, it returns a JSON response with an error code and message.
        /// </returns>
        /// 

        [HttpGet]
        public async Task<IActionResult> CustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AFENumber/GetAllCustomersList", tokenValue);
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
                _logger.LogError($"AFENumber - CustomerFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of JT Orders for filtering.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "AFENumber/GetAllJTOrderBy" endpoint to fetch all available JT Orders.
        /// It deserializes the response data into a list of `SelectListItem` objects and returns it as a JSON response.
        /// </remarks>
        /// <returns>
        /// A JSON response containing a list of JT Orders as `SelectListItem` objects.
        /// If an error occurs, it returns a JSON response with an error code and message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> ByFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("AFENumber/GetAllJTOrderBy", tokenValue);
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
                _logger.LogError($"AFENumber - ByFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approval filters.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "AFENumber/GetApproveBy" endpoint to fetch all available approval filters.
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
                response = await _apiHelper.GetAsync("AFENumber/GetApproveBy", tokenValue);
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
                _logger.LogError($"AFENumber - ByFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes an AFE number by its identifier.
        /// </summary>
        /// <param name="Id">The identifier of the AFE number to be deleted.</param>
        /// <remarks>
        /// This method sends a DELETE request to the "AFENumber/Delete" endpoint with the specified AFE number ID.
        /// It returns a JSON response indicating the result of the operation.
        /// </remarks>
        /// <returns>
        /// A JSON response containing the result of the delete operation.
        /// If the deletion is successful, it returns a response with an OK status code and any relevant data.
        /// If the deletion fails, it returns a response with the error code and message.
        /// </returns>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("AFENumber/Delete?afeNumberId=" + Id, tokenValue);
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
                _logger.LogError($"Holiday - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Handles the upload and processing of an Excel file to import afe number data.
        /// </summary>
        /// <param name="files">The Excel file to be uploaded.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the status of the operation.
        /// Returns a success response if the file is processed and data is saved successfully,
        /// or an error response if the file type is invalid or if an exception occurs during processing.
        /// </returns>
        /// <remarks>
        /// This method checks the file type to ensure it is either an "xls" or "xlsx" format.
        /// It then reads the file and extracts data from the first sheet, converting each row into a 
        /// <see cref="AFENumberViewModel"/> object. The extracted data is then sent to an API for saving.
        /// If the file is valid and the data is successfully saved, a success response is returned.
        /// Otherwise, appropriate error messages are returned for invalid file types or missing files.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> UploadExcel(IFormFile files)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (files != null)
                {
                    var expectedColumns = new List<string> { "AFE#", "Customer", "Lease Location", "Description" }; // Expected column names
                    var actualColumns = new List<string>();

                    IWorkbook workbook;
                    var supportedTypes = new[] { "xls", "xlsx" };
                    var fileExt = Path.GetExtension(files.FileName);
                    fileExt = fileExt.Replace(".", "");
                    if (!supportedTypes.Contains(fileExt))
                    {
                        return Json(new { StatusCode = 400, Message = "Please Select valid file." });
                    }
                    else
                    {
                        if (fileExt.Equals("-xls"))
                        {
                            workbook = new HSSFWorkbook(files.OpenReadStream(), true);
                        }
                        else
                        {
                            workbook = new XSSFWorkbook(files.OpenReadStream());
                        }

                        ISheet sheet = workbook.GetSheetAt(0);

                        try
                        {
                            IRow HeaderRow = sheet.GetRow(0);
                            var headerNames = new Dictionary<string, int>();

                            // Extract column names and store their index positions
                            for (int col = 0; col < HeaderRow.Cells.Count; col++)
                            {
                                string headerName = HeaderRow.GetCell(col).ToString();
                                headerNames[headerName] = col;
                                actualColumns.Add(headerName.Trim());
                            }

                            // Validate columns and get the differences
                            var columnValidationResult = ValidateColumnNames(expectedColumns, actualColumns);

                            if (!string.IsNullOrEmpty(columnValidationResult))
                            {
                                response.Code = (int)HttpStatusCode.InternalServerError;
                                response.Message = columnValidationResult; //"Column names in the Excel file do not match the expected columns.";
                                return Json(response);
                            }

                            List<AFENumberViewModel> custpriceViewModels = new List<AFENumberViewModel>();

                            string AFENum = string.Empty;
                            string LeaseLocName = string.Empty;
                            string CustName = string.Empty;
                            string Description = string.Empty;

                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);

                                LeaseLocName = row.GetCell(headerNames["Lease Location"]) != null ? Convert.ToString(row.GetCell(headerNames["Lease Location"])) : null;
                                CustName = row.GetCell(headerNames["Customer"]) != null ? Convert.ToString(row.GetCell(headerNames["Customer"])) : null;
                                AFENum = row.GetCell(headerNames["AFE#"]) != null ? Convert.ToString(row.GetCell(headerNames["AFE#"])) : null;
                                Description = row.GetCell(headerNames["Description"]) != null ? Convert.ToString(row.GetCell(headerNames["Description"])) : null;
                               

                                AFENumberViewModel cpsd = new AFENumberViewModel();
                                cpsd.LeaseLocationName = LeaseLocName;
                                cpsd.CustomerName = CustName;
                                cpsd.AFENumberOrAFEProperty = AFENum;
                                cpsd.Note = Description;
                              
                                custpriceViewModels.Add(cpsd);
                            }

                            if (custpriceViewModels.Count() > 0)
                            {

                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(custpriceViewModels, Formatting.Indented);
                                response = await _apiHelper.PostAsync("AFENumber/ImportExcelSave", requestBody, tokenValue);
                                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                                {
                                    return Json(response);
                                }
                                else
                                {
                                    return Json(response);
                                }
                            }
                            return Json(response);
                        }
                        catch (Exception ex)
                        {
                            response.Code = (int)HttpStatusCode.InternalServerError;
                            response.Message = ex.Message;
                        }
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please select File";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"AFENumber - UploadExcel  {ex}");
                return Json(response);

            }
            return Json(response);
        }

        private string ValidateColumnNames(List<string> expectedColumns, List<string> actualColumns)
        {
            var missingColumns = expectedColumns.Except(actualColumns).ToList();
            var extraColumns = actualColumns.Except(expectedColumns).ToList();

            var errorMessages = new List<string>();

            if (missingColumns.Any())
            {
                errorMessages.Add($"Excel File Missing columns: {string.Join(", ", missingColumns)}");
            }

            if (extraColumns.Any())
            {
                errorMessages.Add($"Excel File Extra columns: {string.Join(", ", extraColumns)}");
            }

            return errorMessages.Any() ? string.Join(". ", errorMessages) : string.Empty;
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

            string requestBody = JsonConvert.SerializeObject(searchRequest, Newtonsoft.Json.Formatting.Indented);
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

            response = await _apiHelper.PostAsync("AFENumber/GetAllAFENumbers", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                AFENumberViewModelData objDataResponse = JsonConvert.DeserializeObject<AFENumberViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("AFE#", typeof(string));
                dataTable.Columns.Add("Customer", typeof(string));
                dataTable.Columns.Add("Lease Location", typeof(string));
                dataTable.Columns.Add("Description", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[4];
                    values[0] = item.AFENumberOrAFEProperty;
                    values[1] = item.CustomerName;
                    values[2] = item.LeaseLocationName;
                    values[3] = item.Note;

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

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AFENumber.xlsx");
            }
            else
            {
                return null;
            }
        }

        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> AllDelete(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                string requestBody = JsonConvert.SerializeObject(ids, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("AFENumber/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"AFENumber - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

        //[HttpGet]
        //public IActionResult GetItemCodeList()
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
        //        response = await _apiHelper.GetAsync("AFENumber/GetItemCodeList", tokenValue);

        //        if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
        //        {
        //            return Json(response);
        //        }
        //        else
        //        {
        //            return Json(new ApiResponseModel
        //            {
        //                Code = (int)HttpStatusCode.NoContent,
        //                Message = "No item codes found."
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"AFENumberController - GetItemCodeList  {ex.Message}");
        //        return Json(new ApiResponseModel
        //        {
        //            Code = (int)HttpStatusCode.InternalServerError,
        //            Message = "An error occurred while fetching item codes."
        //        });
        //    }
        //}
        [HttpGet]
        public async Task<IActionResult> GetItemCodeList(long subCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync($"AFENumber/GetItemCodeList?subCustomerId={subCustomerId}", tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                else
                {
                    return Json(new ApiResponseModel
                    {
                        Code = (int)HttpStatusCode.NoContent,
                        Message = "No item codes found."
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController - GetItemCodeList  {ex.Message}");
                return Json(new ApiResponseModel
                {
                    Code = (int)HttpStatusCode.InternalServerError,
                    Message = "An error occurred while fetching item codes."
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveManualServiceItems([FromBody] SaveManualImageRequest model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var payload = JsonConvert.SerializeObject(model);

                
                response = await _apiHelper.PostAsync("AFENumber/SaveManualServiceItems", payload, token);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController SaveManualServiceItems - {ex.Message}");
                response = new ApiResponseModel
                {
                    Code = (int)HttpStatusCode.InternalServerError,
                    Message = "An error occurred while saving."
                };
            }

            return Json(response);
        }

		[HttpPost]
		public async Task<IActionResult> UpdateMinimumRequiredImages([FromBody] MinimumRequiredImagesUpdateModel minimumRequiredImagesUpdateModel)
        {
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
				var payload = JsonConvert.SerializeObject(minimumRequiredImagesUpdateModel);


				response = await _apiHelper.PostAsync("AFENumber/minimumRequiredImages", payload, token);
			}
			catch (Exception ex)
			{
				_logger.LogError($"AFENumberController minimumRequiredImages - {ex.Message}");
				response = new ApiResponseModel
				{
					Code = (int)HttpStatusCode.InternalServerError,
					Message = "An error occurred while saving."
				};
			}

			return Json(response);
		}

		[HttpPost]
		public async Task<IActionResult> DeleteImageCountItem(string afeNumber, string itemCodeId)
		{
			ApiResponseModel response = new ApiResponseModel();
			try
			{
				var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                DeleteAfeLineItem deleteAfeLineItem = new DeleteAfeLineItem();
                deleteAfeLineItem.afeNumber = afeNumber;
                deleteAfeLineItem.itemCodeId = itemCodeId;
                var payload = JsonConvert.SerializeObject(deleteAfeLineItem);
				response = await _apiHelper.PostAsync("AFENumber/DeleteImageCountItem",payload ,token);
			}
			catch (Exception ex)
			{
				_logger.LogError($"AFENumberController DeleteImageCountItem - {ex.Message}");
				response = new ApiResponseModel
				{
					Code = (int)HttpStatusCode.InternalServerError,
					Message = "An error occurred while deleting."
				};
			}

			return Json(response);
		}

        [HttpPost]
        public async Task<IActionResult> CloseAFENumber(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("AFENumber/CloseAFENumber?afeNumberId=" + id, null, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError("AFENumber - CloseAFENumber " + ex.Message);
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
            }
            return Json(response);
        }
        [HttpGet]
        public async Task<IActionResult> GetJobTypesBySubCustomer(long subCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var payload = JsonConvert.SerializeObject(subCustomerId);

                response = await _apiHelper.PostAsync("AFEnumber/GetJobTypesBySubCustomer", payload, tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFEnumber - GetJobTypesBySubCustomer {ex.Message}");
                return Json(response);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetJobTypesByCustomer(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var payload = JsonConvert.SerializeObject(customerId);

                response = await _apiHelper.PostAsync("AFEnumber/GetJobTypesByCustomer", payload, tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFEnumber - GetJobTypesBySubCustomer {ex.Message}");
                return Json(response);
            }
        }
    }
}
