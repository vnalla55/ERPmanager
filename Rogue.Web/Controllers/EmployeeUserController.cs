using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
    public class EmployeeUserController : Controller
    {
        private readonly ILogger<EmployeeUserController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly IWebHostEnvironment _env;

        public EmployeeUserController(ILogger<EmployeeUserController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IWebHostEnvironment env)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _env = env;
        }

        /// <summary>
        /// Displays the index view for the employee list with dynamically configured grid columns.
        /// </summary>
        /// <returns>
        /// The <see cref="IActionResult"/> representing the view with the grid column configuration for the employee list.
        /// </returns>
        /// <remarks>
        /// This action retrieves the grid column configuration for the "EmployeeList" from the "Common/GetGridViewColumnDynamic" API
        /// endpoint. The configuration data is deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> objects.
        /// The column configuration is then passed to the view via the <see cref="ViewBag.CloumnList"/> property. If the API response
        /// is unsuccessful or empty, the <see cref="ViewBag.CloumnList"/> is set to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=EmployeeList", tokenValue);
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
        /// Saves or updates the grid column configuration for the "EmployeeList" grid.
        /// </summary>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the grid columns to be saved or updated.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the status of the save operation. The response includes:
        /// - A success status if the grid column configuration was successfully saved or updated.
        /// - An error status if the operation failed, or if no columns were provided.
        /// </returns>
        /// <remarks>
        /// If the <paramref name="columnList"/> is empty, the method sets the response data to 0 and returns it. Otherwise, it creates
        /// an <see cref="AddGirdColumn"/> object, sets the grid columns and grid name, and sends this object to the "Common/SaveGridColumn" API
        /// endpoint via a POST request. The API response is then returned as JSON. If an exception occurs during the process, the exception
        /// message is logged and the error response is returned.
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
                agc.GridName = "EmployeeList";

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
                _logger.LogError($"EmployeeUser - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the grid column configuration for the "EmployeeList" grid.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the grid column configuration. The response includes:
        /// - The grid column configuration if successfully retrieved.
        /// - An error status if the operation fails or if no data is found.
        /// </returns>
        /// <remarks>
        /// The method sends a GET request to the "Common/GetGridViewColumnDynamic" API endpoint with the grid name set to "EmployeeList".
        /// It includes the user's authentication token in the request. The API response is returned as JSON. If an exception occurs during
        /// the process, the exception message is logged and the error response is returned.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=EmployeeList", tokenValue);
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
                _logger.LogError($"EmployeeUser - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of employee users based on the specified search text and data source request.
        /// </summary>
        /// <param name="request">The <see cref="DataSourceRequest"/> object containing pagination and sorting information.</param>
        /// <param name="SearchText">The text used for filtering employee users. If null or whitespace, an empty string is used for filtering.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the paginated list of employee users. The response includes:
        /// - A <see cref="DataSourceResult"/> object with the list of <see cref="EmployeeUserViewModel"/> and the total count if successful.
        /// - A boolean false if the operation fails or if no data is found.
        /// </returns>
        /// <remarks>
        /// The method sends a POST request to the "User/GetEmployeeUserList" API endpoint with the search text and data source request model.
        /// It includes the user's authentication token in the request. The API response is deserialized into a list of employee user view models
        /// and returned as JSON. In case of an error or exception, the exception message is logged, and an error response is returned.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetEmployeeUserList([DataSourceRequest] DataSourceRequest request, string SearchText)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Rogue.Common.Models.SearchRequestModel searchRequest = new Rogue.Common.Models.SearchRequestModel
                {
                    searchText = string.IsNullOrWhiteSpace(SearchText) ? string.Empty : SearchText.Trim(),
                    request = Rogue.Web.Common.CommonHelper.GetDataSourceRequestModel(request),
                };

                string requestBody = JsonConvert.SerializeObject(searchRequest, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                response = await _apiHelper.PostAsync("User/GetEmployeeUserList", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    EmployeeUserViewModelData employee = JsonConvert.DeserializeObject<EmployeeUserViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    List<EmployeeUserViewModel> objDataResponse = employee.Data;
                    var result = new DataSourceResult() { Data = objDataResponse, Total = employee.Total };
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

                _logger.LogError($"EmployeeUser - GetEmployeeUserList  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Provides a list of user status options for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="EmployeeUserStatusModel"/> objects representing user status options.
        /// The list includes:
        /// - "Enabled" with the value "Enable"
        /// - "Disabled" with the value "Disable"
        /// </returns>
        /// <remarks>
        /// The method creates a static list of user status options and returns it as a JSON result.
        /// This list is intended for use in UI components such as dropdowns or filters to allow users to select
        /// the status they wish to filter by. No external API calls or data retrieval are involved in this method.
        /// </remarks>
        public IActionResult UserStatusFilter()
        {
            List<EmployeeUserStatusModel> StatusList = new List<EmployeeUserStatusModel>
            {
                    new  EmployeeUserStatusModel{ Value="Enable", Name = "Enabled" },
                    new EmployeeUserStatusModel{ Value="Disable", Name = "Disabled" }
            };
            return Json(StatusList);
        }

        /// <summary>
        /// Changes the status of an employee user (enable or disable) based on the provided user ID and status.
        /// </summary>
        /// <param name="Id">The unique identifier of the employee user whose status is to be changed.</param>
        /// <param name="IsEnable">A boolean value indicating whether to enable (true) or disable (false) the user.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> representing the result of the operation. The result will include:
        /// - A success response with status code 200 OK if the operation is successful.
        /// - The operation response if it fails, including any relevant error messages or status codes.
        /// </returns>
        /// <remarks>
        /// The method creates an instance of <see cref="EmployeeUserStatusChangeViewModel"/> with the provided parameters
        /// and sends it to the API endpoint "User/EmployeeUserStatusChange" to update the status of the specified user.
        /// The method requires the user to have the "Enable/Disable" permission.
        /// In case of an error, a 500 Internal Server Error status code is returned along with an error message.
        /// </remarks>
        [ValidateUserPermission("Enable/Disable")]
        [HttpPost]
        public async Task<IActionResult> EmployeeUserStatusChange(Guid Id, bool IsEnable)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeUserStatusChangeViewModel request = new EmployeeUserStatusChangeViewModel
                {
                    Id = Id,
                    IsEnable = IsEnable
                };
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("User/EmployeeUserStatusChange", requestBody, tokenValue);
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
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"EmployeeUser - EmployeeUserStatusChange  {ex}");
                return Json(response);
            }
        }


        #region Drop Down filter
        /// <summary>
        /// Retrieves a list of employee names for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects for filtering employee names.
        /// - If successful, returns a JSON object with the employee names data.
        /// - If unsuccessful, returns a JSON object with the error response.
        /// </returns>
        /// <remarks>
        /// The method sends a request to the API endpoint "User/EmployeeListEmployeeNameFilter" to fetch a list of employee names.
        /// It requires the user to have proper authentication credentials. The method returns a list of names in a format
        /// suitable for use in filtering controls, such as dropdown lists.
        /// If an error occurs, the method logs the exception and returns a 500 Internal Server Error status code with an error message.
        /// </remarks>
        public async Task<IActionResult> EmployeeListEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EmployeeListEmployeeNameFilter", tokenValue);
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
                _logger.LogError($"EmployeeUser - EmployeeListEmployeeNameFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of supervisors for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects for filtering supervisors.
        /// - If successful, returns a JSON object with the supervisor data.
        /// - If unsuccessful, returns a JSON object with the error response.
        /// </returns>
        /// <remarks>
        /// The method sends a request to the API endpoint "User/EmployeeListSupervisorFilter" to fetch a list of supervisors.
        /// It requires the user to have proper authentication credentials. The method returns a list of supervisors in a format
        /// suitable for use in filtering controls, such as dropdown lists.
        /// If an error occurs, the method logs the exception and returns a 500 Internal Server Error status code with an error message.
        /// </remarks>
        public async Task<IActionResult> EmployeeListSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EmployeeListSupervisorFilter", tokenValue);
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
                _logger.LogError($"EmployeeUser - EmployeeListSupervisorFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of assigned users for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects for filtering assigned users.
        /// - If successful, returns a JSON object with the assigned user data.
        /// - If unsuccessful, returns a JSON object with the error response.
        /// </returns>
        /// <remarks>
        /// The method sends a request to the API endpoint "User/EmployeeListAssignedUserFilter" to fetch a list of assigned users.
        /// It requires the user to have proper authentication credentials. The method returns a list of assigned users in a format
        /// suitable for use in filtering controls, such as dropdown lists.
        /// If an error occurs, the method logs the exception and returns a 500 Internal Server Error status code with an error message.
        /// </remarks>
        public async Task<IActionResult> EmployeeListAssignedUserFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EmployeeListAssignedUserFilter", tokenValue);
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
                _logger.LogError($"EmployeeUser - EmployeeListAssignedUserFilter  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of employee titles for filtering purposes.
        /// </summary>
        /// <returns>
        /// A <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects for filtering employee titles.
        /// - If successful, returns a JSON object with the employee title data.
        /// - If unsuccessful, returns a JSON object with the error response.
        /// </returns>
        /// <remarks>
        /// The method sends a request to the API endpoint "User/EmployeeListEmployeeTitleFilter" to fetch a list of employee titles.
        /// It requires the user to have proper authentication credentials. The method returns a list of employee titles in a format
        /// suitable for use in filtering controls, such as dropdown lists.
        /// If an error occurs, the method logs the exception and returns a 500 Internal Server Error status code with an error message.
        /// </remarks>
        public async Task<IActionResult> EmployeeListEmployeeTitleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/EmployeeListEmployeeTitleFilter", tokenValue);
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
                _logger.LogError($"EmployeeUser - EmployeeListEmployeeTitleFilter  {ex.Message}");
                return Json(response);
            }
        }
        #endregion
    }
}
