using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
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
    public class MileageRequestController : Controller
    {
        private readonly ILogger<MileageRequestController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public MileageRequestController(ILogger<MileageRequestController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the main view for the mileage request management page.
        /// </summary>
        /// <param name="isListlocation">A flag indicating whether to redirect Back.</param>
        /// <returns>
        /// A view containing the mileage request management page. 
        /// The view is populated with dynamic column configuration and any messages stored in <see cref="TempData"/>.
        /// </returns>
        /// <remarks>
        /// This action retrieves dynamic grid column configurations specific to the "MileageRequest" grid from an API. 
        /// The column configuration data is deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> objects and 
        /// assigned to <see cref="ViewBag.CloumnList"/> for use in the view. 
        /// If no data is retrieved or the response indicates an error, <see cref="ViewBag.CloumnList"/> is set to null.
        /// Any messages stored in <see cref="TempData"/> are also assigned to <see cref="ViewBag.Message"/> for display in the view.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index(string isListlocation= "No")
        {
            TempData["IsListLocation"] = isListlocation;
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=MileageRequest", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                List<GridViewColumnDynamicViewModel> gcdv = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                ViewBag.CloumnList = gcdv;
            }
            else
            {
                ViewBag.CloumnList = null;
            }
            if (TempData["Message"] != null)
                ViewBag.Message = (string)TempData["Message"];
            return View();
        }

        /// <summary>
        /// Saves the dynamic grid column configuration for the "MileageRequest" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid column configuration to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// If the <paramref name="columnList"/> is empty, the response data will be 0.
        /// </returns>
        /// <remarks>
        /// This action method serializes the provided list of grid columns into a JSON string and sends it to the API endpoint 
        /// for saving grid column configurations. The grid name is set to "MileageRequest". 
        /// The response from the API is checked for a successful status code (200 OK). 
        /// In case of an exception, the error is logged, and a JSON response with the error details is returned.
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
                agc.GridName = "MileageRequest";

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
                _logger.LogError($"MileageRequest - SaveGridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid column configuration for the "MileageRequest" grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the grid column configuration data.
        /// If the request fails or no data is retrieved, the response contains the relevant status and error information.
        /// </returns>
        /// <remarks>
        /// This action method requests the dynamic grid column configuration for the "MileageRequest" grid from an API. 
        /// The response from the API is returned directly to the client. 
        /// If an exception occurs during the API call, it is logged, and the response containing the error details is returned.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=MileageRequest", tokenValue);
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
                _logger.LogError($"MileageRequest - GridColumnDynamic  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all mileage requests based on the provided search criteria and data source request.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> object containing pagination and sorting information for the request.</param>
        /// <param name="SearchText">A string used for filtering mileage requests based on the search text.</param>
        /// <returns>
        /// A JSON result containing a <see cref="DataSourceResult"/> with the mileage request data and the total count of records. 
        /// If the request fails or no data is found, a JSON result indicating failure is returned.
        /// </returns>
        /// <remarks>
        /// This action method creates a <see cref="Rogue.Common.Models.SearchRequestModel"/> object with the provided search text and data source request.
        /// It then serializes this model to JSON and sends it to the API endpoint for retrieving mileage requests.
        /// The API response is deserialized into a <see cref="MileageRequestViewModelData"/> object.
        /// The result is a <see cref="DataSourceResult"/> containing the mileage request data and total count.
        /// In case of an exception, the error is logged, and a JSON response with error details is returned.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllMileageRequest([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("MileageRequest/GetAllMileageRequest", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    MileageRequestViewModelData objDataResponse = JsonConvert.DeserializeObject<MileageRequestViewModelData>(response.Data.ToString());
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

                _logger.LogError($"MileageRequestControlller - GetAllMileageRequest  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for adding a new mileage request.
        /// </summary>
        /// <returns>
        /// The view for adding a mileage request with pre-populated data if available. 
        /// In case of failure or an exception, an empty <see cref="MileageRequestViewModel"/> is returned.
        /// </returns>
        /// <remarks>
        /// This action method attempts to retrieve initial data for adding a mileage request by calling the API endpoint "MileageRequest/Add".
        /// If the API response is successful and contains data, the method deserializes it into a <see cref="MileageRequestViewModel"/> object.
        /// It sets the view state for adding a new request and populates the model with additional data, such as the current date and the user's ID if they are an employee.
        /// If the API call fails or an exception occurs, the method logs the error and returns an empty <see cref="MileageRequestViewModel"/> to the view.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddMileageRequest(string isListlocation="No")
        {
            try
            {
                TempData["IsListLocation"] = isListlocation;
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageRequest/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    MileageRequestViewModel mileageRequestViewModel = JsonConvert.DeserializeObject<MileageRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Save";
                    if (UserSession.UserRoles.Contains("Employee"))
                    {
                        mileageRequestViewModel.EmployeeId = UserSession.UserID;
                    }
                    mileageRequestViewModel.Date = DateTime.Now;
                    return View(mileageRequestViewModel);
                }
                else
                {
                    ViewBag.IsAddUpdateText = "Save";
                    return View(new MileageRequestViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestControlller - AddMileageRequest  {ex}");
                return View(new MileageRequestViewModel());
            }
        }

        /// <summary>
        /// Retrieves the details of a mileage setting based on the provided setting ID.
        /// </summary>
        /// <param name="mileageSettingId">The unique identifier of the mileage setting to retrieve.</param>
        /// <returns>
        /// A JSON result containing the details of the mileage setting. If the API call is unsuccessful or an exception occurs, returns `null`.
        /// </returns>
        /// <remarks>
        /// This method calls the API endpoint "MileageRequest/GetMileageSetting" with the specified setting ID.
        /// If the API response is successful and contains data, the method deserializes it into a <see cref="MileageRequestViewModel"/> object and returns it.
        /// If the API call fails or no data is returned, the method still returns the `MileageRequestViewModel` object, though it may be empty.
        /// If an exception occurs during the process, the method logs the error and returns `null`.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> GetMileageSetting(Guid mileageSettingId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                MileageRequestViewModel mileageRequestViewModel = new MileageRequestViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageRequest/GetMileageSetting?mileageSettingId=" + mileageSettingId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    mileageRequestViewModel = JsonConvert.DeserializeObject<MileageRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(mileageRequestViewModel);
                }
                else
                {
                    return Json(mileageRequestViewModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestControlller - GetMileageSetting  {ex}");
                return null;
            }
        }

        /// <summary>
        /// Saves or updates a mileage request based on the provided view model.
        /// </summary>
        /// <param name="request">The <see cref="MileageRequestViewModel"/> object containing the details to be saved or updated.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the save or update operation. The result contains a status code and message from the API response.
        /// In case of an error or exception, the method returns the error details.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided <see cref="MileageRequestViewModel"/> object into a JSON request body and sends it to the API endpoint "MileageRequest/Save".
        /// It then processes the API response. If the response is successful (HTTP 200 OK) and contains data, the method stores a message in `TempData` and returns the JSON result.
        /// If the response is not successful, it still stores the message in `TempData` and returns the JSON result.
        /// If an exception occurs during this process, the method logs the error, sets the response code to Internal Server Error (HTTP 500), and returns the error details.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(MileageRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("MileageRequest/Save", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    TempData["Message"] = response.Message;
                    return Json(response);
                }
                else
                {
                    TempData["Message"] = response.Message;
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"MileageRequestControlller - Save  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Displays the view for editing an existing mileage request based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the mileage request to edit.</param>
        /// <returns>
        /// A view for editing the mileage request if the API call is successful and returns data. 
        /// If the API call fails or an exception occurs, the method returns `null`.
        /// </returns>
        /// <remarks>
        /// This method calls the API endpoint "MileageRequest/Edit" with the specified ID to retrieve the details of the mileage request to be edited.
        /// If the API response is successful (HTTP 200 OK) and contains data, the method deserializes the response into a <see cref="MileageRequestViewModel"/> object,
        /// sets the view state to indicate an update operation, and returns the view "AddMileageRequest" populated with the retrieved data.
        /// If the API call is not successful or an exception occurs, the method logs the error and returns `null`.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string Id, string isListlocation = "No")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TempData["IsListLocation"] = isListlocation;
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageRequest/Edit?id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    MileageRequestViewModel mileageRequestViewModel = JsonConvert.DeserializeObject<MileageRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddMileageRequest", mileageRequestViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"MileageRequestControlller - Edit  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a mileage request based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the mileage request to delete.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the delete operation. If the API call is successful, it returns the API response.
        /// In case of failure or an exception, it returns the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API endpoint "MileageRequest/Delete" with the specified ID to delete the mileage request.
        /// If the API response is successful (HTTP 200 OK) and contains data, the method returns the JSON response from the API.
        /// If the API call is not successful or an exception occurs, the method logs the error, sets the response code to Internal Server Error (HTTP 500), 
        /// and returns the JSON result containing the error details.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("MileageRequest/Delete?Id=" + Id, tokenValue);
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
                _logger.LogError($"MileageRequestControlller - Delete  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects a mileage request based on the provided ID and status.
        /// </summary>
        /// <param name="id">The unique identifier of the mileage request to approve or reject.</param>
        /// <param name="status">The approval status to set for the mileage request. Typically, this is an integer representing the status.</param>
        /// <param name="reason">An optional reason for rejecting the mileage request. This parameter is ignored if the status is not a rejection.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the approval or rejection operation. The result contains the status code and message from the API response.
        /// In case of an error or exception, the method returns the error details.
        /// </returns>
        /// <remarks>
        /// This method constructs an <see cref="ApproveRejectViewModel"/> object with the provided ID, status, and reason (if applicable).
        /// It then serializes this object into a JSON request body and sends it to the API endpoint "MileageRequest/ChangeApprovedStatus".
        /// If the API response is successful (HTTP 200 OK), the method returns the JSON response from the API.
        /// If the API call is not successful, the method returns the JSON result from the API.
        /// If an exception occurs during this process, the method logs the error and returns the JSON response containing the error details.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> MileageRequestApproveReject(Guid id, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    Id = id,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("MileageRequest/ChangeApprovedStatus", requestBody, tokenValue);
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
                _logger.LogError($"MileageRequestControlller - MileageRequestApproveReject  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approved status options for mileage requests, excluding the "Draft" status.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="EnumModel"/> objects representing the available approved statuses.
        /// Each <see cref="EnumModel"/> object contains an integer value and a string name corresponding to an enumeration value, except for "Draft".
        /// </returns>
        /// <remarks>
        /// This method generates a list of approved statuses by retrieving all values from the <see cref="ApprovedStatusEnum"/> enumeration.
        /// It excludes the status value corresponding to "Draft" from the list.
        /// The method converts the enumeration values to <see cref="EnumModel"/> objects, where each object contains the integer value and name of the enumeration value.
        /// The resulting list is returned as a JSON result.
        /// </remarks>
        [HttpGet]
        public IActionResult MileageRequestApprovedStatusFilter()
        {
            List<EnumModel> enumApprovedStatus = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(p => p.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumApprovedStatus);
        }

        /// <summary>
        /// Retrieves a list of billable status options (Yes/No) for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON result containing a list of <see cref="SelectListItem"/> objects representing the "Yes" and "No" options.
        /// Each <see cref="SelectListItem"/> object contains the text and value for the billable status options.
        /// </returns>
        /// <remarks>
        /// This method uses the <see cref="CommonMethods.YesNoDropDownList"/> method to generate a list of "Yes" and "No" options.
        /// The resulting list is returned as a JSON result, suitable for use in dropdown lists or filters.
        /// </remarks>
        [HttpGet]
        public IActionResult BillableStatusFilter()
        {
            List<SelectListItem> billabeList = CommonMethods.YesNoDropDownList();
            return Json(billabeList);
        }

        /// <summary>
        /// Retrieves and displays the details of a mileage request specified by the given ID.
        /// </summary>
        /// <param name="id">The unique identifier of the mileage request.</param>
        /// <returns>
        /// A view containing the details of the mileage request if found; otherwise, a null result.
        /// If an exception occurs, a JSON response with an internal server error message is returned.
        /// </returns>
        /// <remarks>
        /// This method fetches the details of a mileage request from the API using the provided ID.
        /// If the request is successful and the data is available, it is deserialized into a <see cref="MileageRequestViewModel"/>
        /// and returned to the view. In case of any errors, an internal server error response is logged and returned.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageRequest/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    MileageRequestViewModel MileageRequestViewModel = JsonConvert.DeserializeObject<MileageRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(MileageRequestViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"MileageRequestControlller - DetailView  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of employees for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of employees as <see cref="SelectListItem"/> if the request is successful and data is available;
        /// otherwise, it returns a JSON response with the error code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to fetch a list of employees. The data is deserialized into a list of <see cref="SelectListItem"/>
        /// objects and returned as a JSON response. If an error occurs during the request, an internal server error response is returned, and the error
        /// is logged for troubleshooting.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageRequest/GetEmployeeFilter", tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"MileageRequest - GetEmployeeFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of mileage options for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of mileage options as <see cref="SelectListItem"/> if the request is successful and data is available;
        /// otherwise, it returns a JSON response with the error code and message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to fetch a list of mileage options. The data is deserialized into a list of <see cref="SelectListItem"/>
        /// objects and returned as a JSON response. If an error occurs during the request, an internal server error response is returned, and the error
        /// is logged for troubleshooting.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> GetMileageFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("MileageRequest/GetMileageFilter", tokenValue);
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
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"MileageRequest - GetMileageFilter  {ex}");
                return Json(response);
            }
        }
    }
}
