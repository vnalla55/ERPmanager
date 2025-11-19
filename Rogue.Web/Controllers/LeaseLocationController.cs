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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class LeaseLocationController : Controller
    {
        private readonly ILogger<LeaseLocationController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public LeaseLocationController(ILogger<LeaseLocationController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for lease locations, with optional filtering based on the list location parameter.
        /// </summary>
        /// <param name="isListlocation">A string parameter indicating whether to filter the lease locations as a list or not.</param>
        /// <returns>
        /// The view for lease locations. If the API call to retrieve grid view columns is successful, the view is provided with a list
        /// of grid view column definitions. If the API call fails or returns no data, the view is provided with a null column list.
        /// </returns>
        /// <remarks>
        /// This method sets the <c>isListlocation</c> parameter in <see cref="TempData"/> to indicate whether to display the data as a list.
        /// It then sends a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the grid name "LeaseLocation" to retrieve
        /// the dynamic grid view columns for lease locations. The retrieved data is deserialized and assigned to <see cref="ViewBag.CloumnList"/>.
        /// If the API call is unsuccessful or no data is returned, <see cref="ViewBag.CloumnList"/> is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation)
        {
            TempData["IsListLocation"] = isListlocation;

            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=LeaseLocation", tokenValue);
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
        /// Saves the dynamic grid column settings for lease locations.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the dynamic columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation. If the <paramref name="columnList"/> is empty, the response data is set to 0.
        /// If the save operation is successful, the response is returned with the HTTP status code 200 (OK). In case of failure, the response is returned with the relevant status code.
        /// </returns>
        /// <remarks>
        /// This method first checks if the <paramref name="columnList"/> is empty. If so, it sets the response data to 0 and returns it.
        /// If the list is not empty, it creates an <see cref="AddGirdColumn"/> object, assigns the <paramref name="columnList"/> and a predefined grid name "LeaseLocation" to it.
        /// It then serializes the object to JSON and sends a POST request to the API endpoint "Common/SaveGridColumn" with the serialized data and authentication token.
        /// The response from the API is returned as JSON. In case of an exception, the error message is logged and the response is returned as JSON with the appropriate error code.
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
                agc.GridName = "LeaseLocation";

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
                _logger.LogError($"LeaseLocation - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column settings for lease locations.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column settings. If the API call is successful and data is returned, the response will include the grid column settings.
        /// If the API call fails or returns no data, the response will include the failure details.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the API endpoint "Common/GetGridViewColumnDynamic" with the query parameter "gridName" set to "LeaseLocation".
        /// It retrieves the dynamic grid column settings for the specified grid name. If the API call is successful and returns data, the data is returned as JSON.
        /// In case of failure or no data, the response from the API is returned as JSON. If an exception occurs, the error message is logged, and the response is returned as JSON with the appropriate error details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=LeaseLocation", tokenValue);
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
                _logger.LogError($"LeaseLocation - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all lease location records with optional search and pagination.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">Optional search text to filter the lease locations.</param>
        /// <returns>
        /// A JSON result containing the lease location data and total count. If the API call is successful and data is returned, the result will include the lease location data and total count for pagination.
        /// If the API call fails or returns no data, the result will be false.
        /// </returns>
        /// <remarks>
        /// This method makes a POST request to the API endpoint "LeaseLocation/GetAllLeaseLocation" with a request body containing search and pagination information.
        /// It converts the API response into a <see cref="DataSourceResult"/> object that includes the data and total count for lease locations. 
        /// In case of failure or no data, the response from the API is returned as JSON with a false value. If an exception occurs, the error message is logged, and the response is returned as JSON with appropriate error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllLeaseLocation([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("LeaseLocation/GetAllLeaseLocation", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    LeaseLocationViewModelData objDataResponse = JsonConvert.DeserializeObject<LeaseLocationViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"LeaseLocation - GetAllLeaseLocation  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the form to add a new lease location.
        /// </summary>
        /// <param name="isListlocation">A string parameter indicating whether the location is part of a list or not.</param>
        /// <returns>
        /// A view containing the form to add a new lease location. If the API call is successful and data is returned, the view will be populated with the lease location data.
        /// If the API call fails or returns no data, the view will be empty with a new <see cref="LeaseLocationViewModel"/> instance.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the API endpoint "LeaseLocation/Add" to retrieve the necessary data for adding a new lease location.
        /// It populates the view with the data if the API response is successful. If the response is not successful or data is not returned, it provides an empty view for adding a new lease location.
        /// In case of an exception, an error message is logged, and an empty view with a new <see cref="LeaseLocationViewModel"/> instance is returned.
        /// The <paramref name="isListlocation"/> parameter is stored in <see cref="TempData"/> to indicate if the location is part of a list.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddLeaseLocation(string isListlocation)
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;

                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    LeaseLocationViewModel leaseLocationViewModel = JsonConvert.DeserializeObject<LeaseLocationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Add";
                    return View(leaseLocationViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return View(new LeaseLocationViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocation - AddLeaseLocation  {ex.Message}");
                ViewBag.IsViewOnly = false;
                return View(new LeaseLocationViewModel());
            }
        }

        /// <summary>
        /// Saves or updates a lease location based on the provided <see cref="LeaseLocationViewModel"/> data.
        /// </summary>
        /// <param name="request">An instance of <see cref="LeaseLocationViewModel"/> containing the lease location details to be saved or updated.</param>
        /// <returns>
        /// A JSON result containing the API response.
        /// If the save or update operation is successful and the API response code is OK (200), the method returns the API response as JSON.
        /// If the operation is not successful or the API response does not contain data, the method still returns the API response as JSON.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <paramref name="request"/> object to JSON and sends it to the API endpoint "LeaseLocation/Save" using a POST request.
        /// It handles any exceptions that may occur during this process by logging the error message and returning an Internal Server Error response with the exception message.
        /// The method also includes the necessary authentication token extracted from the user's claims for authorization purposes.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(LeaseLocationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                if (!string.IsNullOrEmpty(request.BranchsIdsJson))
                {
                    request.BranchsIds = JsonConvert.DeserializeObject<List<long>>(request.BranchsIdsJson);
                }
                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("LeaseLocation/Save", requestBody, tokenValue);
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

                _logger.LogError($"LeaseLocation - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the lease location details for editing based on the provided lease ID.
        /// </summary>
        /// <param name="leaseid">The unique identifier of the lease location to be edited.</param>
        /// <param name="isListlocation">A string indicating if the view should be treated as a list location.</param>
        /// <param name="IsViewOnly">A boolean flag indicating if the view should be read-only. Defaults to <c>false</c>.</param>
        /// <returns>
        /// The view to edit the lease location details, if successful. If an error occurs or the response does not contain data, the method returns <c>null</c>.
        /// The view is named "AddLeaseLocation" and is populated with the details of the lease location retrieved from the API.
        /// </returns>
        /// <remarks>
        /// This method fetches the lease location details from the API endpoint "LeaseLocation/Edit" using a GET request.
        /// It sets the view to read-only mode based on the <paramref name="IsViewOnly"/> flag.
        /// If an exception occurs during the process, it logs the error message and returns an Internal Server Error response with the exception message.
        /// The method also includes the necessary authentication token extracted from the user's claims for authorization purposes.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string leaseid, string isListlocation, bool IsViewOnly = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/Edit?leaselocationId=" + leaseid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    LeaseLocationViewModel leaseLocationViewModel = JsonConvert.DeserializeObject<LeaseLocationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    if (IsViewOnly)
                        ViewBag.IsViewOnly = true;
                    else
                        ViewBag.IsViewOnly = false;
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddLeaseLocation", leaseLocationViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"LeaseLocation - Edit  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a lease location identified by the provided unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the lease location to be deleted.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the delete operation.
        /// If successful, it returns a JSON response with the status code of OK (200). If the operation fails or if an error occurs,
        /// it returns a JSON response with the appropriate status code and error message.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API endpoint "LeaseLocation/Delete" to remove the specified lease location.
        /// The authentication token required for authorization is extracted from the user's claims.
        /// If an exception occurs during the process, the method logs the error message and returns an Internal Server Error response with the exception message.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var leaseLocationId = Id.ToString();
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = "";
            try
            {
                tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("LeaseLocation/Delete?leaselocationId=" + leaseLocationId, tokenValue);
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
                response.Message = $"{ex.Message}";

                _logger.LogError($"LeaseLocation - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Changes the approve or reject status of a lease location and optionally provides a rejection reason.
        /// </summary>
        /// <param name="leaseId">The unique identifier of the lease location whose approval status is to be changed.</param>
        /// <param name="approvedStatus">The new approval status to be set for the lease location. Typically, this would be a status code representing approved or rejected.</param>
        /// <param name="rejectReason">An optional reason for rejection, applicable if the approval status indicates rejection. Default is an empty string.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the status change operation.
        /// If the operation is successful, it returns a JSON response with the status code of OK (200). If it fails or if an error occurs,
        /// it returns a JSON response with the appropriate status code and error message.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint "LeaseLocation/ChangeApprovedStatus" to update the approval status of the specified lease location.
        /// The request body includes the lease ID, new approval status, and an optional rejection reason. The authentication token required for authorization
        /// is extracted from the user's claims.
        /// If an exception occurs during the process, the method logs the error message and returns an Internal Server Error response with the exception message.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ChangeApprovedStatus(List<Guid> lIdS, int status, string rejectReason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    IdSList = lIdS,
                    ApprovedStatus = status,
                    RejectReason = rejectReason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("LeaseLocation/ChangeApprovedStatus", requestBody, tokenValue);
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
                                response.Message = $"Lease Location(s): {ApprovedName} status changed to {statusText} successfully.";
                            }
                            else if (jtAmodal.All(r => r.Status == 3)) // All failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.FailedDependency;
                                response.Message = $"Lease Location(s): {ApprovedName} status change failed. Reason: {jtAmodal.FirstOrDefault().Message}";
                            }
                            else if (jtAmodal.Any(r => r.Status == 3)) // Some approved, some failed
                            {
                                var ApprovedName = string.Join(", ", jtAmodal.Where(p => p.Status == 1).Select(p => p.Name.ToString()));
                                var FailedName = string.Join(", ", jtAmodal.Where(p => p.Status == 3).Select(p => p.Name.ToString()));
                                response.Code = (int)HttpStatusCode.Ambiguous;

                                if (!string.IsNullOrEmpty(ApprovedName) && !string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Lease Location(s): {ApprovedName} status changed to {statusText} successfully. And Lease Location(s): {FailedName} status change failed.";
                                }
                                else if (!string.IsNullOrEmpty(FailedName))
                                {
                                    response.Message = $"Lease Location(s): {FailedName} status change failed.";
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

                _logger.LogError($"LeaseLocation - ChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of counties based on the provided state ID and returns it as a JSON response for populating a dropdown list.
        /// </summary>
        /// <param name="stateId">The unique identifier of the state for which the counties are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of counties as `SelectListItem` objects, which can be used to populate a dropdown list.
        /// If the operation is successful, the response will include a list of counties. If the operation fails or if an error occurs,
        /// the response will include the appropriate error message or status code.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "LeaseLocation/FillCounty" with the specified state ID as a query parameter.
        /// It uses the authentication token extracted from the user's claims to authorize the request.
        /// If the request is successful, the method deserializes the response data into a list of `SelectListItem` objects and returns it as a JSON response.
        /// If an exception occurs during the process, the method logs the error message and returns a JSON response with the error information.
        /// </remarks>
        public async Task<IActionResult> FillCountyDdl(long stateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/FillCounty?stateId=" + stateId, tokenValue);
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
                _logger.LogError($"JobTicketTaxMaster - FillCountyDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of cities based on the provided county ID and returns it as a JSON response for populating a dropdown list.
        /// </summary>
        /// <param name="countyId">The unique identifier of the county for which the cities are to be retrieved.</param>
        /// <returns>
        /// A JSON result containing a list of cities as `SelectListItem` objects, which can be used to populate a dropdown list.
        /// If the operation is successful, the response will include a list of cities. If the operation fails or if an error occurs,
        /// the response will include the appropriate error message or status code.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "LeaseLocation/FillCity" with the specified county ID as a query parameter.
        /// It uses the authentication token extracted from the user's claims to authorize the request.
        /// If the request is successful, the method deserializes the response data into a list of `SelectListItem` objects and returns it as a JSON response.
        /// If an exception occurs during the process, the method logs the error message and returns a JSON response with the error information.
        /// </remarks>
        public async Task<IActionResult> FillCityDdl(long countyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/FillCity?countyId=" + countyId, tokenValue);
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
                _logger.LogError($"JobTicketTaxMaster - FillCityDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approved status options for filtering and returns it as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `EnumModel` objects, each representing an approved status type.
        /// The list includes all status types from the `ApprovedStatusEnum` enumeration except for the "Draft" status.
        /// Each `EnumModel` object includes an integer value and a string name corresponding to the enumeration values.
        /// </returns>
        /// <remarks>
        /// This method gets all values from the `ApprovedStatusEnum` enumeration and converts them into a list of `EnumModel` objects.
        /// It excludes the "Draft" status from the list. The method then returns this list as a JSON response.
        /// This can be used to populate dropdowns or filters in the UI where users can select from various approved status options.
        /// </remarks>
        [HttpGet]
        public IActionResult StatusFilter()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(c => c.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves and displays detailed information for a specific lease location.
        /// </summary>
        /// <param name="leaseid">The unique identifier for the lease location to retrieve details for.</param>
        /// <param name="isListlocation">A flag indicating whether the view should be in list location mode.</param>
        /// <returns>
        /// A view containing the detailed information of the specified lease location.
        /// If the data retrieval is successful and the data is available, it returns a view with the `LeaseLocationViewModel` model.
        /// If the data retrieval fails or the data is not found, it returns null.
        /// </returns>
        /// <remarks>
        /// This method fetches detailed information for a lease location based on the provided `leaseid` by calling an API endpoint.
        /// The data is then deserialized into a `LeaseLocationViewModel` and passed to the view.
        /// If there is an error during data retrieval, an error is logged, and an internal server error response is returned.
        /// The method also sets a `TempData` value to indicate whether the view should be in list location mode.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> Views(string leaseid, string isListlocation)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/Edit?leaselocationId=" + leaseid, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    LeaseLocationViewModel leaseLocationViewModel = JsonConvert.DeserializeObject<LeaseLocationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("Views", leaseLocationViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"LeaseLocation - Views  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Retrieves and displays the history details for a specific lease location based on the provided history ID.
        /// </summary>
        /// <param name="id">The unique identifier for the history record to retrieve details for.</param>
        /// <returns>
        /// A partial view containing the history details of the specified lease location.
        /// If the data retrieval is successful and the data is available, it returns a partial view with the `HistoryDetailListViewModel` model.
        /// If the data retrieval fails or the data is not found, it returns a partial view with an empty `HistoryDetailListViewModel` model.
        /// </returns>
        /// <remarks>
        /// This method fetches the history details for a lease location based on the provided `id` by calling an API endpoint.
        /// The data is then deserialized into a `HistoryDetailListViewModel` and passed to the partial view.
        /// If there is an error during data retrieval, an error is logged, and an empty `HistoryDetailListViewModel` is passed to the view.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ViewHistoryDetail(Guid id)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/ViewHistoryDetail?historyId=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    HistoryDetailListViewModel historyDetailListViewModel = JsonConvert.DeserializeObject<HistoryDetailListViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return PartialView("_HistoryDetails", historyDetailListViewModel);
                }
                else
                {
                    return PartialView("_HistoryDetails", new HistoryDetailListViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCodes - ViewHistoryDetail  {ex}");
                return PartialView("_HistoryDetails", new HistoryDetailListViewModel());
            }
        }

        /// <summary>
        /// Retrieves and returns a list of AFE items for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects if the data retrieval is successful and data is available.
        /// If the data retrieval fails or if an error occurs, the response includes the error details.
        /// </returns>
        /// <remarks>
        /// This method calls an API endpoint to fetch the list of AFE items. 
        /// The response is then deserialized into a list of `SelectListItem` objects and returned as a JSON result.
        /// If an error occurs during data retrieval, the error is logged, and the response code is set to `InternalServerError`.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> AFEFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/GetAllJTAFE", tokenValue);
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
        /// Retrieves and returns a list of lease locations for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects if the data retrieval is successful and data is available.
        /// If the data retrieval fails or if an error occurs, the response includes the error details.
        /// </returns>
        /// <remarks>
        /// This method calls an API endpoint to fetch the list of lease locations.
        /// The response is then deserialized into a list of `SelectListItem` objects and returned as a JSON result.
        /// If an error occurs during data retrieval, the error is logged, and the response code is set to `InternalServerError`.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> LeaseLocFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/GetAllLeaseLocsList", tokenValue);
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
        /// Retrieves and returns a list of customers for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects if the data retrieval is successful and data is available.
        /// If the data retrieval fails or if an error occurs, the response includes the error details.
        /// </returns>
        /// <remarks>
        /// This method calls an API endpoint to fetch the list of customers.
        /// The response is then deserialized into a list of `SelectListItem` objects and returned as a JSON result.
        /// If an error occurs during data retrieval, the error is logged, and the response code is set to `InternalServerError`.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> CustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/GetAllCustomersList", tokenValue);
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
        /// Retrieves a list of sub customers.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "LeaseLocation/GetSubCustomersByCustomerId" endpoint to fetch all available sub customers.
        /// It deserializes the response data into a list of `SelectListItem` objects and returns it as a JSON response.
        /// </remarks>
        /// <returns>
        /// A JSON response containing a list of sub customers as `SelectListItem` objects.
        /// If an error occurs, it returns a JSON response with an error code and message.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> GetSubCustomers(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/GetSubCustomersByCustomerId?customerId=" + customerId, token);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<SelectListItem> data = JsonConvert.DeserializeObject<List<SelectListItem>>(
                        response.Data.ToString(),
                        new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All }
                    );
                    response.Data = data;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController - GetSubCustomers  {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Failed to fetch subcustomers.";
            }

            return Json(response);
        }

        /// <summary>
        /// Retrieves and returns a list of order-by options for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects if the data retrieval is successful and data is available.
        /// If the data retrieval fails or if an error occurs, the response includes the error details.
        /// </returns>
        /// <remarks>
        /// This method calls an API endpoint to fetch the list of order-by options.
        /// The response is then deserialized into a list of `SelectListItem` objects and returned as a JSON result.
        /// If an error occurs during data retrieval, the error is logged, and the response code is set to `InternalServerError`.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> ByFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/GetAllJTOrderBy", tokenValue);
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
        /// Retrieves and returns a list of cities for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects if the data retrieval is successful and data is available.
        /// If the data retrieval fails or if an error occurs, the response includes the error details.
        /// </returns>
        /// <remarks>
        /// This method calls an API endpoint to fetch the list of cities.
        /// The response is then deserialized into a list of `SelectListItem` objects and returned as a JSON result.
        /// If an error occurs during data retrieval, the error is logged, and the response code is set to `InternalServerError`.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> CityFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/GetAllCity", tokenValue);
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
                _logger.LogError($"LeaseLocation - CityFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and returns a list of states for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects if the data retrieval is successful and data is available.
        /// If the data retrieval fails or if an error occurs, the response includes the error details.
        /// </returns>
        /// <remarks>
        /// This method calls an API endpoint to fetch the list of states.
        /// The response is then deserialized into a list of `SelectListItem` objects and returned as a JSON result.
        /// If an error occurs during data retrieval, the error is logged, and the response code is set to `InternalServerError`.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> StateFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/GetAllState", tokenValue);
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
                _logger.LogError($"LeaseLocation - StateFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and returns a list of countries for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of `SelectListItem` objects if the data retrieval is successful and data is available.
        /// If the data retrieval fails or if an error occurs, the response includes the error details.
        /// </returns>
        /// <remarks>
        /// This method calls an API endpoint to fetch the list of countries.
        /// The response is then deserialized into a list of `SelectListItem` objects and returned as a JSON result.
        /// If an error occurs during data retrieval, the error is logged, and the response code is set to `InternalServerError`.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> CountryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/GetAllCountry", tokenValue);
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
                _logger.LogError($"LeaseLocation - CountryFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Handles the upload and processing of an Excel file to import lease location data.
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
        /// <see cref="HolidayMasterViewModel"/> object. The extracted data is then sent to an API for saving.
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
                    var expectedColumns = new List<string> { "Lease Location", "Customer", "Address", "City", "State", "ZipCode" }; // Expected column names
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

                            List<LeaseLocationViewModel> custpriceViewModels = new List<LeaseLocationViewModel>();

                            string LeaseLocName = string.Empty;
                            string CustName = string.Empty;
                            string Address = string.Empty;
                            string State = string.Empty;
                            string City = string.Empty;
                            string Zipcode = string.Empty;
                            ////string AFE = string.Empty;


                            for (int rowNo = 1; rowNo < sheet.PhysicalNumberOfRows; rowNo++)
                            {
                                IRow row = sheet.GetRow(rowNo);

                                LeaseLocName = row.GetCell(headerNames["Lease Location"]) != null ? Convert.ToString(row.GetCell(headerNames["Lease Location"])) : null;
                                CustName = row.GetCell(headerNames["Customer"]) != null ? Convert.ToString(row.GetCell(headerNames["Customer"])) : null;
                                Address = row.GetCell(headerNames["Address"]) != null ? Convert.ToString(row.GetCell(headerNames["Address"])) : null;
                                State = row.GetCell(headerNames["State"]) != null ? Convert.ToString(row.GetCell(headerNames["State"])) : null;
                                City = row.GetCell(headerNames["City"]) != null ? Convert.ToString(row.GetCell(headerNames["City"])) : null;
                                Zipcode = row.GetCell(headerNames["ZipCode"]) != null ? Convert.ToString(row.GetCell(headerNames["ZipCode"])) : null;
                                ////AFE = row.GetCell(headerNames["AFE # / Property #"]) != null ? Convert.ToString(row.GetCell(headerNames["AFE # / Property #"])) : null;

                               
                                LeaseLocationViewModel cpsd = new LeaseLocationViewModel();
                                cpsd.LeaseLocationName = LeaseLocName;
                                cpsd.CustomerName = CustName;
                                cpsd.Address = Address;
                                cpsd.State = State;
                                cpsd.City = City;
                                cpsd.ZipCode = Zipcode;
                                ////cpsd.AFENumber = AFE;

                                custpriceViewModels.Add(cpsd);
                            }

                            if (custpriceViewModels.Count() > 0)
                            {

                                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                                string requestBody = JsonConvert.SerializeObject(custpriceViewModels, Formatting.Indented);
                                response = await _apiHelper.PostAsync("LeaseLocation/ImportExcelSave", requestBody, tokenValue);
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
                _logger.LogError($"Customer - UploadExcel  {ex}");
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

            response = await _apiHelper.PostAsync("LeaseLocation/GetAllLeaseLocation", requestBody, tokenValue);
            if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                LeaseLocationViewModelData objDataResponse = JsonConvert.DeserializeObject<LeaseLocationViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                // var assignedList = _Repository.GetAssignedModelList(request, out _TotalCount) as List<AssignedModelViewModel>;

                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Lease Location", typeof(string));
                dataTable.Columns.Add("Customer", typeof(string));
                dataTable.Columns.Add("Address", typeof(string));
                dataTable.Columns.Add("City", typeof(string));
                dataTable.Columns.Add("State", typeof(string));
                dataTable.Columns.Add("ZipCode", typeof(string));

                foreach (var item in objDataResponse.Data)
                {
                    var values = new object[6];
                    values[0] = item.LeaseLocationName;
                    values[1] = item.CustomerName;
                    values[2] = item.Address;
                    values[3] = item.City;
                    values[4] = item.State;
                    values[5] = item.ZipCode;

                    dataTable.Rows.Add(values);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add(dataTable, "Data");
                    worksheet.Columns().AdjustToContents();
                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        FileContents = stream.ToArray();
                    }
                }

                return File(FileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "LeaseLocations.xlsx");
            }
            else
            {
                return null;
            }
        }


        public async Task<IActionResult> GetBranchLocation(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/GetBranchLocation?customerId=" + customerId, tokenValue);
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
                _logger.LogError($"JobTicketTaxMaster - GetBranchLocation  {ex.Message}");
                return Json(response);
            }
        }


        public async Task<IActionResult> FillBranchsLocations(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/FillBranchsLocations?customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data!=null)
                {
                    CustomerBranchsLocationsModel data = JsonConvert.DeserializeObject<CustomerBranchsLocationsModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"LeaseLocationController - GetBranchLocation  {ex}");
                return Json(response);
            }
        }

        public async Task<IActionResult> FillLeaseLocationsBySubCustomer(long subCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("LeaseLocation/FillLeaseLocationsBySubCustomer?subCustomerId=" + subCustomerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerBranchsLocationsModel data = JsonConvert.DeserializeObject<CustomerBranchsLocationsModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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
                _logger.LogError($"LeaseLocationController - GetBranchLocation  {ex}");
                return Json(response);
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
                response = await _apiHelper.PostAsync("LeaseLocation/AllDelete", requestBody, tokenValue);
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
                _logger.LogError($"LeaseLocation - AllDelete  {ex.Message}");
                return Json(response);
            }
        }

    }
}
