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
    public class ClockInClockOutController : Controller
    {
        private readonly ILogger<ClockInClockOutController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public ClockInClockOutController(ILogger<ClockInClockOutController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the main view for managing Clock In/Clock Out records.
        /// </summary>
        /// <returns>
        /// A <see cref="ViewResult"/> representing the view for managing Clock In/Clock Out records.
        /// The view is populated with dynamic grid column information based on the "ClockInClockOut" grid name.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the token value for the current user from claims.</item>
        ///     <item>Sends a GET request to the "Common/GetGridViewColumnDynamic" endpoint with the grid name "ClockInClockOut" to fetch dynamic grid column information.</item>
        ///     <item>Deserializes the response data into a list of <see cref="GridViewColumnDynamicViewModel"/> objects if the request is successful.</item>
        ///     <item>Sets the <see cref="ViewBag.CloumnList"/> property with the retrieved column data to be used in the view.</item>
        ///     <item>Sets <see cref="ViewBag.CloumnList"/> to null if the request fails or no data is returned.</item>
        /// </list>
        /// <para>
        /// The <see cref="ViewBag.CloumnList"/> property is used to pass dynamic grid column information from the controller to the view.
        /// </para>
        /// <para>
        /// The method uses the current user's claims to get an authentication token required for accessing the API.
        /// </para>
        /// </remarks>

        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ClockInClockOut", tokenValue);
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
        /// Saves dynamic grid column settings for the "ClockInClockOut" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the columns to be saved.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> that indicates the result of the save operation. If successful, the response will include the result data.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Checks if the provided column list is empty. If so, it returns a response indicating zero data.</item>
        ///     <item>Creates an instance of <see cref="AddGirdColumn"/> and sets its properties with the provided column list and the grid name "ClockInClockOut".</item>
        ///     <item>Retrieves a token value from the current user's claims to authenticate the request.</item>
        ///     <item>Serializes the <see cref="AddGirdColumn"/> object into JSON format.</item>
        ///     <item>Sends an HTTP POST request to the "Common/SaveGridColumn" API endpoint with the serialized request body.</item>
        ///     <item>Returns the API response as a JSON result. If the save operation is successful, the response code is set to <see cref="HttpStatusCode.OK"/>.</item>
        /// </list>
        /// <para>
        /// If an exception occurs during the process, it logs the error and returns the API response with an error status.
        /// </para>
        /// <exception cref="Exception">Thrown if there is an issue with retrieving the token, serializing the request, or posting the data to the API.</exception>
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
                agc.GridName = "ClockInClockOut";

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
                _logger.LogError($"ClockInClockOut - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves dynamic grid column settings for the "ClockInClockOut" grid.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the grid column settings. The result will include data if the retrieval is successful, otherwise, it will contain an appropriate error response.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves a token value from the current user's claims to authenticate the request.</item>
        ///     <item>Sends an HTTP GET request to the "Common/GetGridViewColumnDynamic" API endpoint with the query parameter "gridName" set to "ClockInClockOut".</item>
        ///     <item>Returns the API response as a JSON result. If the retrieval is successful, the response code is set to <see cref="HttpStatusCode.OK"/>.</item>
        /// </list>
        /// <para>
        /// If an exception occurs during the process, it logs the error and returns the API response with an appropriate status.
        /// </para>
        /// <exception cref="Exception">Thrown if there is an issue with retrieving the token, sending the request, or handling the API response.</exception>
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=ClockInClockOut", tokenValue);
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
                _logger.LogError($"ClockInClockOut - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of approved status types as enumeration models.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="EnumModel"/> objects, each representing an approved status type with its value and name.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves all values of the <see cref="ApprovedStatusEnum"/> enumeration.</item>
        ///     <item>Converts each enumeration value to an <see cref="EnumModel"/> object, which includes the integer value and the name of the enumeration.</item>
        ///     <item>Returns the list of <see cref="EnumModel"/> objects as a JSON result.</item>
        /// </list>
        /// <para>
        /// This endpoint is intended to provide a list of approved status types that can be used for filtering or selection in the UI.
        /// </para>
        /// </remarks>
        [HttpGet]
        public IActionResult StatusFilters()
        {
            List<EnumModel> enumJobPayType = ((ApprovedStatusEnum[])Enum.GetValues(typeof(ApprovedStatusEnum))).Select(c => new EnumModel() { Value = (int)c, Name = c.ToString() }).ToList();
            return Json(enumJobPayType);
        }

        /// <summary>
        /// Retrieves a paginated list of clock-in and clock-out records based on the specified search criteria and date range.
        /// </summary>
        /// <param name="request">An object containing the paging and sorting information for the data source request.</param>
        /// <param name="SearchText">A search text used to filter the records.</param>
        /// <param name="FromDate">The start date of the date range to filter the records.</param>
        /// <param name="ToDate">The end date of the date range to filter the records.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a <see cref="DataSourceResult"/> with the filtered clock-in and clock-out records and the total number of records.
        /// The result includes the data as a list of <see cref="ClockInClockOutViewData"/> and the total count of records matching the criteria.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Creates a <see cref="SearchRequestModel"/> object with the search text, paging information, user ID, and date range.</item>
        ///     <item>Serializes the <see cref="SearchRequestModel"/> to JSON format.</item>
        ///     <item>Sends a POST request to the "ClockInClockOut/GetAllClockInClockOut" endpoint with the serialized search request.</item>
        ///     <item>Deserializes the response data into a <see cref="ClockInClockOutViewData"/> object if the response is successful.</item>
        ///     <item>Returns a <see cref="DataSourceResult"/> containing the data and total count if successful, otherwise returns false.</item>
        /// </list>
        /// <para>
        /// This endpoint is intended to provide a list of clock-in and clock-out records for display in a grid or similar UI component.
        /// </para>
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllClockInClockOut([DataSourceRequest] DataSourceRequest request, string SearchText, DateTime FromDate, DateTime ToDate)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                    UserId = UserSession.UserRoles.Contains("Employee") ? UserSession.UserID : Guid.Empty,
                    DueDateStart = FromDate,
                    DueDateEnd = ToDate,
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("ClockInClockOut/GetAllClockInClockOut", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ClockInClockOutViewData objDataResponse = JsonConvert.DeserializeObject<ClockInClockOutViewData>(response.Data.ToString());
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

                _logger.LogError($"ClockInClockOut - GetAllClockInClockOut  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Displays the view for adding a new clock-in or clock-out record.
        /// </summary>
        /// <returns>
        /// A <see cref="IActionResult"/> that renders a view with a <see cref="ClockInClockOutModel"/> model.
        /// If successful, the view is populated with a model for adding a clock-in or clock-out record. 
        /// If there is an issue retrieving the data, the view is rendered with a new, empty <see cref="ClockInClockOutModel"/>.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves an empty or pre-populated <see cref="ClockInClockOutModel"/> from the "ClockInClockOut/Add" endpoint.</item>
        ///     <item>Sets the job date to the current date and time.</item>
        ///     <item>Sets the view bag property <see cref="ViewBag.IsAddUpdateText"/> to "Save".</item>
        ///     <item>If the user role contains "Employee", assigns the current user's ID to the <see cref="ClockInClockOutModel.EmployeeId"/> property.</item>
        ///     <item>Returns the view with the populated <see cref="ClockInClockOutModel"/> model if data retrieval is successful, or an empty model if there is an error.</item>
        /// </list>
        /// <para>
        /// This endpoint is intended to provide a form for adding new clock-in or clock-out records. 
        /// </para>
        /// </remarks>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> AddClockInClockOut()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ClockInClockOut/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ClockInClockOutModel clockInClockOutModel = JsonConvert.DeserializeObject<ClockInClockOutModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    clockInClockOutModel.JobDate = DateTime.Now;
                    ViewBag.IsAddUpdateText = "Save";
                    if (UserSession.UserRoles.Contains("Employee"))
                    {
                        clockInClockOutModel.EmployeeId = UserSession.UserID;
                    }
                    return View(clockInClockOutModel);
                }
                else
                {
                    ViewBag.IsAddUpdateText = "Save";
                    return View(new ClockInClockOutModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOut - AddClockInClockOut  {ex.Message}");
                return View(new ClockInClockOutModel());
            }
        }

        /// <summary>
        /// Retrieves the details for editing an existing clock-in or clock-out record and displays the edit form.
        /// </summary>
        /// <param name="Id">The unique identifier of the clock-in or clock-out record to edit.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that renders the edit view for the specified record. 
        /// If the record is successfully retrieved, the view is populated with the <see cref="ClockInClockOutModel"/> model for editing.
        /// If the data retrieval fails, the method returns <c>null</c>.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Calls the "ClockInClockOut/Edit" endpoint to retrieve the details of the record with the specified ID.</item>
        ///     <item>Deserializes the retrieved data into a <see cref="ClockInClockOutModel"/> object.</item>
        ///     <item>Sets the view bag property <see cref="ViewBag.IsAddUpdateText"/> to "Update".</item>
        ///     <item>Returns the "AddClockInClockOut" view with the populated <see cref="ClockInClockOutModel"/> model if the record is successfully retrieved.</item>
        ///     <item>Returns <c>null</c> if the data retrieval fails.</item>
        /// </list>
        /// <para>
        /// This endpoint is intended to provide a form for editing existing clock-in or clock-out records. 
        /// </para>
        /// </remarks>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> Edit(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ClockInClockOut/Edit?Id=" + Id, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ClockInClockOutModel clockInClockOutModel = JsonConvert.DeserializeObject<ClockInClockOutModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    ViewBag.IsAddUpdateText = "Update";
                    return View("AddClockInClockOut", clockInClockOutModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ClockInClockOut - Edit  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves a new clock-in or clock-out record, or updates an existing record based on the provided model.
        /// </summary>
        /// <param name="request">The <see cref="ClockInClockOutModel"/> object containing the data to be saved or updated.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> indicating the success or failure of the operation. 
        /// If the operation is successful, it returns the API response.
        /// If an error occurs, it returns the API response with an error code and message.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Serializes the <paramref name="request"/> object into a JSON string.</item>
        ///     <item>Calls the "ClockInClockOut/Save" endpoint to save or update the record with the provided data.</item>
        ///     <item>Returns the API response in JSON format if the operation is successful.</item>
        ///     <item>Returns the API response in JSON format with an error code and message if an exception occurs.</item>
        /// </list>
        /// <para>
        /// The <paramref name="request"/> parameter should be populated with the details of the clock-in or clock-out record 
        /// that needs to be saved or updated. The response from the API will indicate whether the operation was successful or not.
        /// </para>
        /// </remarks>
        public async Task<IActionResult> SaveOrUpdate(ClockInClockOutModel request)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("ClockInClockOut/Save", requestBody, tokenValue);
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
                _logger.LogError($"ClockInClockOut - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Updates the aproved or reject status of a clock-in or clock-out record.
        /// </summary>
        /// <param name="Id">The unique identifier of the record whose status is to be changed.</param>
        /// <param name="approvedStatus">The new approval status to be set. This value typically represents an enumeration for status (e.g., Approved, Rejected).</param>
        /// <param name="reason">An optional reason for rejecting the record. This parameter is used only when <paramref name="approvedStatus"/> indicates rejection.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the API response. 
        /// If the status change operation is successful, it returns the API response indicating success.
        /// If the operation fails, it returns the API response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Creates an <see cref="ApproveRejectViewModel"/> object with the provided <paramref name="Id"/>, <paramref name="approvedStatus"/>, and <paramref name="reason"/>.</item>
        ///     <item>Serializes the <see cref="ApproveRejectViewModel"/> object into a JSON string.</item>
        ///     <item>Sends a POST request to the "ClockInClockOut/ChangeApprovedStatus" endpoint with the serialized data to update the record's approval status.</item>
        ///     <item>Returns the API response in JSON format if the operation is successful.</item>
        ///     <item>Returns the API response in JSON format with an error code and message if an exception occurs.</item>
        /// </list>
        /// <para>
        /// The <paramref name="Id"/> parameter specifies the record whose status is being updated. The <paramref name="approvedStatus"/> 
        /// parameter determines the new status of the record, and <paramref name="reason"/> is used to provide an explanation if the status is rejected.
        /// </para>
        /// </remarks>
        [ValidateUserPermission("Approve/Reject")]
        public async Task<IActionResult> ChangeApprovedStatus(int Id, int approvedStatus, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    NewId = Id,
                    ApprovedStatus = approvedStatus,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("ClockInClockOut/ChangeApprovedStatus", requestBody, tokenValue);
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

                _logger.LogError($"ClockInClockOut - ChangeApprovedStatus  {ex.Message}");
                return Json(response);
            }

        }

        /// <summary>
        /// Deletes a clock-in or clock-out record by its identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the record to be deleted.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the API response.
        /// If the deletion operation is successful, it returns the API response indicating success.
        /// If the operation fails, it returns the API response with the error details.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the token value for the current user from claims.</item>
        ///     <item>Sends a DELETE request to the "ClockInClockOut/Delete" endpoint with the record identifier to delete the specified record.</item>
        ///     <item>Returns the API response in JSON format if the deletion is successful.</item>
        ///     <item>Returns the API response in JSON format with an error code and message if an exception occurs.</item>
        /// </list>
        /// <para>
        /// The <paramref name="Id"/> parameter specifies the unique identifier of the clock-in or clock-out record to be deleted.
        /// </para>
        /// </remarks>
        [ValidateUserPermission("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.DeleteAsync("ClockInClockOut/Delete?Id=" + Id, tokenValue);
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

                _logger.LogError($"ClockInClockOut - Delete  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the supervisor name for a given employee identifier.
        /// </summary>
        /// <param name="empId">The unique identifier of the employee whose supervisor name is to be retrieved.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the API response with the supervisor name.
        /// If the request is successful, it returns the API response with the supervisor name data.
        /// If the request fails, it returns the API response indicating the failure.
        /// </returns>
        /// <remarks>
        /// This method performs the following actions:
        /// <list type="bullet">
        ///     <item>Retrieves the token value for the current user from claims.</item>
        ///     <item>Sends a GET request to the "ClockInClockOut/FillSupervisorName" endpoint with the employee identifier to fetch the supervisor name.</item>
        ///     <item>Returns the API response in JSON format if the retrieval is successful.</item>
        ///     <item>Returns the API response in JSON format if an exception occurs during the process.</item>
        /// </list>
        /// <para>
        /// The <paramref name="empId"/> parameter specifies the unique identifier of the employee for whom the supervisor name is to be fetched.
        /// </para>
        /// </remarks>
        public async Task<IActionResult> FillSupervisorName(Guid empId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ClockInClockOut/FillSupervisorName?Id=" + empId, tokenValue);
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
                _logger.LogError($"JobTicket - FillProjectBidItemDdl  {ex.Message}");
                return Json(response);
            }




        }

        #region Dropdown Filter
        /// <summary>
        /// Retrieves a list of clockinclockout employee name for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of clockinclockout employee names as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of clockinclockout employee names from the "ClockInClockOut/ClockInClockOutEmployeeNameFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> ClockInClockOutEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ClockInClockOut/ClockInClockOutEmployeeNameFilter", tokenValue);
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
                _logger.LogError($"ClockInClockOut - ClockInClockOutEmployeeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of clockinclockout supervisor for filtering purposes.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of clockinclockout supervisors as select list items.
        /// If the operation is successful, the response will include the base unit names for filtering.
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch a list of clockinclockout supervisors from the "ClockInClockOut/ClockInClockOutSupervisorFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns a JSON response with error details.
        /// </remarks>
        public async Task<IActionResult> ClockInClockOutSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ClockInClockOut/ClockInClockOutSupervisorFilter", tokenValue);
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
                _logger.LogError($"ClockInClockOut - ClockInClockOutSupervisorFilter  {ex.Message}");
                return Json(response);
            }
        }
        #endregion
    }
}
