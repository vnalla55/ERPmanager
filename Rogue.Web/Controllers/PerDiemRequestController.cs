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
    public class PerDiemRequestController : Controller
    {
        private readonly ILogger<EmployeeOnboarding> _logger;
        private readonly IApiHelper _apiHelper;
        private readonly IClaimsHelper _claimsHelper;

        public PerDiemRequestController(ILogger<EmployeeOnboarding> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _apiHelper = apiHelper;
            _claimsHelper = claimsHelper;

        }

        /// <summary>
        /// Displays the main view for the PerDiemRequest grid with dynamic columns based on user permissions.
        /// </summary>
        /// <returns>
        /// The view displaying the grid with dynamic columns for PerDiemRequest.
        /// If the grid column configuration is retrieved successfully, it is passed to the view via ViewBag.
        /// If not, ViewBag.CloumnList is set to null.
        /// </returns>
        /// <remarks>
        /// This method retrieves the grid column configuration for the PerDiemRequest grid from an API.
        /// It uses the token obtained from user claims for authentication.
        /// The retrieved column configuration is stored in ViewBag.CloumnList, which is then used by the view to render the grid.
        /// If the API request fails or no data is found, ViewBag.CloumnList is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PerDiemRequest", tokenValue);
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
        /// Saves the configuration of grid columns for the PerDiemRequest grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the save operation.
        /// If the column list is empty, a response with data set to 0 is returned.
        /// If the save operation is successful, the response is returned with the status code OK.
        /// If the save operation fails, the response is returned with the status code indicating the failure.
        /// </returns>
        /// <remarks>
        /// This method serializes the list of <see cref="GridColumn"/> objects into JSON format and sends it to the server for saving.
        /// It uses the token obtained from user claims for authentication.
        /// In case of an exception, an error message is logged, and the response is returned with an appropriate error status.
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
                agc.GridName = "PerDiemRequest";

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
                _logger.LogError($"PerDiemRequest - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the configuration of grid columns for the PerDiemRequest grid.
        /// </summary>
        /// <returns>
        /// A JSON result containing the configuration of grid columns.
        /// If the request is successful and data is available, the response is returned with the status code OK.
        /// If the request fails or no data is available, the response is returned with the appropriate status code.
        /// </returns>
        /// <remarks>
        /// This method sends a request to retrieve the grid column configuration for the specified grid name.
        /// It uses the token obtained from user claims for authentication.
        /// In case of an exception, an error message is logged, and the response is returned with an appropriate error status.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=PerDiemRequest", tokenValue);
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
                _logger.LogError($"PerDiemRequest - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of Per Diem requests based on search criteria and pagination information.
        /// </summary>
        /// <param name="request">The data source request containing pagination and sorting information.</param>
        /// <param name="SearchText">The text to search for in the Per Diem requests.</param>
        /// <returns>
        /// A JSON result containing the list of Per Diem requests along with pagination information.
        /// If the request is successful, the response includes the data and total count.
        /// If the request fails or no data is found, the response will be false.
        /// </returns>
        /// <remarks>
        /// This method sends a request to retrieve Per Diem requests based on the provided search text and pagination information.
        /// It uses the token obtained from user claims for authentication.
        /// In case of an exception, an error message is logged, and the response is returned with an appropriate error status.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllPerDiemRequest([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("PerDiemRequest/GetAllPerDiemRequest", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerDiemRequestListViewModelData objDataResponse = JsonConvert.DeserializeObject<PerDiemRequestListViewModelData>(response.Data.ToString());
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

                _logger.LogError($"PerDiemRequestControlller - GetAllPerDiemRequest  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the form to add a new Per Diem request.
        /// </summary>
        /// <returns>
        /// A view containing a form to add a new Per Diem request.
        /// If the request is successful and data is available, the view is populated with the model data.
        /// If the request fails or no data is available, a new view model is provided for the form.
        /// </returns>
        /// <remarks>
        /// This method retrieves the necessary data for adding a new Per Diem request.
        /// It sets the `IsAddUpdateText` flag to "Save" for indicating that the operation is for adding a new request.
        /// If the user has the "Employee" role, the `EmployeeId` is set from the session.
        /// In case of an exception, an error message is logged, and an empty view model is returned.
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddPerDiemRequest()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemRequest/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerDiemRequestViewModel itemClassViewModel = JsonConvert.DeserializeObject<PerDiemRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Save";

                    if (UserSession.UserRoles.Contains("Employee"))
                    {
                        itemClassViewModel.EmployeeId = UserSession.UserID;
                    }

                    return View(itemClassViewModel);
                }
                else
                {
                    ViewBag.IsAddUpdateText = "Save";
                    return View(new PerDiemRequestViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestControlller - AddPerDiemRequest  {ex.Message}");
                return View(new PerDiemRequestViewModel());
            }
        }

        /// <summary>
        /// Retrieves a specific Per Diem request based on the provided ID.
        /// </summary>
        /// <param name="perdiemId">The unique identifier of the Per Diem request to retrieve.</param>
        /// <returns>
        /// A JSON response containing the details of the requested Per Diem.
        /// If the request is successful and data is available, the Per Diem request model is returned as JSON.
        /// If no data is found or the request fails, an empty model is returned.
        /// If an exception occurs, no data is returned, and the exception is logged.
        /// </returns>
        /// <remarks>
        /// This method fetches the details of a Per Diem request by sending a GET request to the API endpoint.
        /// The response data is deserialized into a `PerDiemRequestViewModel` and returned as JSON.
        /// If an error occurs during the process, an error message is logged, and `null` is returned.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> GetPerDiem(Guid perdiemId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                PerDiemRequestViewModel perdiemModel = new PerDiemRequestViewModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemRequest/GetPerDiem?perdiemId=" + perdiemId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    perdiemModel = JsonConvert.DeserializeObject<PerDiemRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(perdiemModel);
                }
                else
                {
                    return Json(perdiemModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestControlller - GetPerDiem  {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Saves or updates a Per Diem request based on the provided view model.
        /// </summary>
        /// <param name="request">The view model containing the details of the Per Diem request to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the result of the save or update operation.
        /// If the operation is successful and the response contains data, the result is returned as JSON.
        /// If the response does not contain data, the same response is returned.
        /// If an exception occurs during the process, the response is set to indicate an internal server error, and the exception is logged.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to the API endpoint to save or update the Per Diem request.
        /// The view model is serialized into JSON and sent as the request body.
        /// If the response code is OK and contains data, it is returned as JSON.
        /// If the response does not meet these criteria, the response is returned as is.
        /// In case of an exception, the error message is logged, and an internal server error response is returned.
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(PerDiemRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("PerDiemRequest/Save", requestBody, tokenValue);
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

                _logger.LogError($"PerDiemRequestControlller - Save  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves and displays the details of a specific Per Diem request for editing.
        /// </summary>
        /// <param name="Id">The unique identifier of the Per Diem request to retrieve.</param>
        /// <returns>
        /// If successful and data is available, returns the view for updating a Per Diem request with the model populated.
        /// If the data is not available, returns `null`.
        /// If an exception occurs, logs the error and returns a JSON response indicating an internal server error.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint to retrieve the details of a Per Diem request by its ID.
        /// The response data is deserialized into a `PerDiemRequestViewModel` and passed to the "UpdatePerDiemRequest" view.
        /// The `ViewBag.IsAddUpdateText` is set to "Update" to indicate the view is for updating an existing record.
        /// In case of an exception, the error is logged, and an internal server error response is returned.
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemRequest/Edit?id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerDiemRequestViewModel perDiemRequestViewModel = JsonConvert.DeserializeObject<PerDiemRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("UpdatePerDiemRequest", perDiemRequestViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PerDiemRequestControlller - Edit  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Deletes a specific Per Diem request based on the provided ID.
        /// </summary>
        /// <param name="Id">The unique identifier of the Per Diem request to delete.</param>
        /// <returns>
        /// A JSON response indicating the result of the delete operation.
        /// If the delete operation is successful and the response contains data, the result is returned as JSON.
        /// If the response does not contain data, the same response is returned.
        /// If an exception occurs during the process, the response is set to indicate an internal server error, and the exception is logged.
        /// </returns>
        /// <remarks>
        /// This method sends a DELETE request to the API endpoint to remove a Per Diem request by its ID.
        /// If the response code is OK and contains data, it is returned as JSON.
        /// If the response does not meet these criteria, the response is returned as is.
        /// In case of an exception, the error message is logged, and an internal server error response is returned.
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("PerDiemRequest/Delete?Id=" + Id, tokenValue);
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
                _logger.LogError($"PerDiemRequestControlller - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Approves or rejects a Per Diem request based on the provided ID, status, and optional reason.
        /// </summary>
        /// <param name="id">The unique identifier of the Per Diem request to approve or reject.</param>
        /// <param name="status">The status to set for the Per Diem request. Typically, this would be an approval or rejection indicator.</param>
        /// <param name="reason">An optional reason for rejecting the request, if applicable.</param>
        /// <returns>
        /// A JSON response indicating the result of the approval or rejection operation.
        /// If the operation is successful and the response code is OK, the result is returned as JSON.
        /// If the operation is not successful, the response is returned as is.
        /// If an exception occurs during the process, the error is logged and a JSON response is returned indicating an error.
        /// </returns>
        /// <remarks>
        /// This method creates an `ApproveRejectViewModel` containing the request ID, status, and reason (if any), and serializes it into JSON.
        /// A POST request is sent to the API endpoint to change the approval status of the Per Diem request.
        /// The response from the API is returned as JSON.
        /// In case of an exception, the error message is logged, and a JSON response indicating an internal server error is returned.
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> PerDiemRequestApproveReject(Guid id, int status, string reason = "")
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
                response = await _apiHelper.PostAsync("PerDiemRequest/ChangeApprovedStatus", requestBody, tokenValue);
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
                _logger.LogError($"PerDiemRequestControlller - PerDiemRequestApproveReject  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approved statuses for Per Diem settings, excluding the "Draft" status.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of `EnumModel` objects representing the approved statuses.
        /// Each `EnumModel` includes a value and name for the approved status, except for the "Draft" status which is excluded.
        /// </returns>
        /// <remarks>
        /// This method generates a list of all values from the `ApprovedStatusEnum` enumeration.
        /// It filters out the "Draft" status and converts the remaining enumeration values into a list of `EnumModel` objects.
        /// The resulting list is returned as a JSON response.
        /// </remarks>
        [HttpGet]
        public IActionResult PerDiemSettingApprovedStatusFilter()
        {
            List<EnumModel> enumApprovedStatus = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).Where(p => p.Value != (int)ApprovedStatusEnum.Draft).ToList();
            return Json(enumApprovedStatus);
        }

        /// <summary>
        /// Retrieves a list of billable status options (Yes/No) for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of `SelectListItem` objects representing the billable status options.
        /// Each `SelectListItem` represents either "Yes" or "No", which can be used for filtering criteria.
        /// </returns>
        /// <remarks>
        /// This method uses the `CommonMethods.YesNoDropDownList` utility method to generate a list of billable status options.
        /// The resulting list is returned as a JSON response, which can be used in dropdown lists or filters within the application.
        /// </remarks>
        [HttpGet]
        public IActionResult BillableStatusFilter()
        {
            List<SelectListItem> billabeList = CommonMethods.YesNoDropDownList();
            return Json(billabeList);
        }

        /// <summary>
        /// Retrieves and displays the details of a specific Per Diem request based on the provided identifier.
        /// </summary>
        /// <param name="id">The identifier of the Per Diem request to retrieve details for.</param>
        /// <returns>
        /// A view containing the details of the Per Diem request if successful; otherwise, it returns a JSON response with error information.
        /// </returns>
        /// <remarks>
        /// This method uses the provided identifier to fetch the details of a Per Diem request from the API. If the request is successful and data is returned,
        /// it deserializes the data into a `PerDiemRequestViewModel` and passes it to the view for display. In case of failure or an exception,
        /// it logs the error and returns a JSON response with the error details.
        /// </remarks>
        [ValidateUserPermission("DetailView")]
        public async Task<IActionResult> DetailView(string id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemRequest/Edit?id=" + id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PerDiemRequestViewModel perDiemRequestViewModel = JsonConvert.DeserializeObject<PerDiemRequestViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(perDiemRequestViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"PerDiemRequestControlller - DetailView  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of employee names to use as a filter for Per Diem requests.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of `SelectListItem` objects with employee names if the request is successful;
        /// otherwise, a JSON response with error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to an API endpoint to fetch a list of employee names. 
        /// The names are returned as a list of `SelectListItem` objects, which can be used to populate a dropdown or filter.
        /// If the API call fails or an exception occurs, the method logs the error and returns a JSON response with error information.
        /// </remarks>
        public async Task<IActionResult> PerDiemRequestEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemRequest/PerDiemRequestEmployeeNameFilter", tokenValue);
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
                _logger.LogError($"PerDiemRequest - PerDiemRequestEmployeeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of Per Diem request names to use as a filter.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of `SelectListItem` objects with Per Diem request names if the request is successful;
        /// otherwise, a JSON response with error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to an API endpoint to fetch a list of Per Diem request names. 
        /// The names are returned as a list of `SelectListItem` objects, which can be used to populate a dropdown or filter.
        /// If the API call fails or an exception occurs, the method logs the error and returns a JSON response with error information.
        /// </remarks>
        public async Task<IActionResult> PerDiemRequestNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemRequest/PerDiemRequestNameFilter", tokenValue);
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
                _logger.LogError($"PerDiemRequest - PerDiemRequestNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of units of measure (UOM) for filtering Per Diem requests.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of `SelectListItem` objects representing units of measure if the request is successful; 
        /// otherwise, a JSON response with error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to an API endpoint to fetch a list of units of measure (UOM) for Per Diem requests. 
        /// The UOM values are returned as a list of `SelectListItem` objects, which can be used to populate a dropdown or filter.
        /// If the API call fails or an exception occurs, the method logs the error and returns a JSON response with error information.
        /// </remarks>
        public async Task<IActionResult> PerDiemRequestUOMFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemRequest/PerDiemRequestUOMFilter", tokenValue);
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
                _logger.LogError($"PerDiemRequest - PerDiemRequestUOMFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of job ticket for filtering Per Diem requests.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of `SelectListItem` objects representing job types if the request is successful; 
        /// otherwise, a JSON response with error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to an API endpoint to fetch a list of job types (JT) for Per Diem requests. 
        /// The job types are returned as a list of `SelectListItem` objects, which can be used to populate a dropdown or filter.
        /// If the API call fails or an exception occurs, the method logs the error and returns a JSON response with error information.
        /// </remarks>
        public async Task<IActionResult> PerDiemJTFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PerDiemRequest/PerDiemJTFilter", tokenValue);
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
                _logger.LogError($"PerDiemRequest - PerDiemJTFilter  {ex.Message}");
                return Json(response);
            }
        }
    }
}
