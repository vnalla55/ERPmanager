using Kendo.Mvc.UI;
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
    public class AuthLogController : Controller
    {
        private readonly ILogger<AuthLogController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public AuthLogController(ILogger<AuthLogController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the index view for the "AuthLog" grid, including dynamic grid columns.
        /// </summary>
        /// <returns>
        /// The index view with dynamic grid column information populated in the ViewBag.
        /// If the operation fails, the ViewBag.CloumnList is set to null.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to fetch dynamic grid columns for the "AuthLog" grid view from the API.
        /// The grid column information is then passed to the view through the ViewBag.
        /// In case of an error during the API call, the method logs the error and sets the ViewBag.CloumnList to null.
        /// </remarks>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AuthLog", tokenValue);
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
        /// Saves or updates the dynamic grid columns for the "AuthLog" grid view.
        /// </summary>
        /// <param name="columnList">The list of grid columns to be saved or updated.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the operation.
        /// If the column list is empty, the response will indicate no data was saved.
        /// </returns>
        /// <remarks>
        /// This method serializes the provided grid column list and sends it to the API endpoint to save the dynamic grid columns for "AuthLog".
        /// If an exception occurs, the method logs the error and returns the API response with error details.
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
                agc.GridName = "AuthLog";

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
                _logger.LogError($"AuthLog - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the dynamic grid columns for the "AuthLog" grid view.
        /// </summary>
        /// <returns>
        /// A JSON response containing the grid column information.
        /// If the operation is successful, the response will include the grid columns for "AuthLog".
        /// If the response code is not OK or the data is null, the same response object is returned with the current status.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to fetch dynamic grid columns based on the grid name "AuthLog".
        /// In case of an exception, the method logs the error and returns the API response with error details.
        /// </remarks>
        public async Task<IActionResult> GetGridColumnDynamic()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=AuthLog", tokenValue);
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
                _logger.LogError($"AuthLog - GridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves all authentication logs based on the specified search criteria and data source request.
        /// </summary>
        /// <param name="request">The data source request containing filtering, sorting, and paging options.</param>
        /// <param name="SearchText">Optional search text to filter authentication logs.</param>
        /// <returns>
        /// A JSON response containing a data source result with the filtered list of authentication logs.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a POST request to retrieve a list of authentication logs from the "User/GetAuthLog" API endpoint.
        /// The request includes search criteria and data source request parameters.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> GetAllAuthLog([DataSourceRequest] DataSourceRequest request, string SearchText)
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

                response = await _apiHelper.PostAsync("User/GetAuthLog", requestBody, tokenValue);
                if (response != null && response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserLoginHistoryViewModelData objDataResponse = JsonConvert.DeserializeObject<UserLoginHistoryViewModelData>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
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

                _logger.LogError($"AuthLog - GetAllAuthLog  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of email filters for authentication logs.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of select list items representing email filters.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to retrieve the email filters from the "User/GetAuthLogListEmailFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> GetEmailFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/GetAuthLogListEmailFilter", tokenValue);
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
                _logger.LogError($"User - GetAuthLogListEmailFilter  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of IP filters for authentication logs.
        /// </summary>
        /// <returns>
        /// A JSON response containing a list of select list items representing IP filters.
        /// If the operation fails, returns a JSON response with an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to retrieve the IP filters from the "User/GetAuthLogListIPFilter" API endpoint.
        /// In case of an exception, the method logs the error and returns an API response with error details.
        /// </remarks>
        [HttpGet]
        public async Task<IActionResult> GetIPFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/GetAuthLogListIPFilter", tokenValue);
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
                _logger.LogError($"User - GetAuthLogListIPFilter  {ex}");
                return Json(response);
            }
        }
    }
}
