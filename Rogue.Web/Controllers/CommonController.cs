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
    public class CommonController : Controller
    {
        private readonly ILogger<CommonController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public CommonController(ILogger<CommonController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves dynamic grid view column configurations for a specified grid name.
        /// </summary>
        /// <param name="gridName">The name of the grid for which column configurations are requested.</param>
        /// <returns>
        /// A JSON result containing the column configurations for the specified grid. 
        /// If the API call is successful, the response will include a list of <see cref="GridViewColumnDynamicViewModel"/> objects.
        /// If the API call fails or no data is found, the response will still be returned, but with an appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method performs an API call to retrieve grid column configurations based on the provided grid name.
        /// If the API call succeeds, the column configurations are deserialized into a list of <see cref="GridViewColumnDynamicViewModel"/> objects
        /// and included in the JSON response. If an error occurs, an internal server error status code is returned along with the error message.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [HttpGet]
        public async Task<IActionResult> GetGridViewColumnDynamic(string gridName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetGridViewColumnDynamic?gridName=" + gridName, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    List<GridViewColumnDynamicViewModel> gridViewColumnDynamicViewModel = JsonConvert.DeserializeObject<List<GridViewColumnDynamicViewModel>>(response.Data.ToString());
                    response.Data = gridViewColumnDynamicViewModel;
                    return Json(response);
                }
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"Common - GetGridViewColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves the dynamic column configurations for a specified grid.
        /// </summary>
        /// <param name="gridName">The name of the grid for which the column configurations are being saved.</param>
        /// <param name="columnList">A list of <see cref="GridColumn"/> objects representing the column configurations to be saved.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation. 
        /// If the column list is empty or the grid name is null or empty, the response will contain a data value of 0.
        /// If the API call succeeds, the response will include the result of the API operation.
        /// If the API call fails, the response will still be returned with an appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method performs a POST API call to save column configurations for a specified grid name.
        /// If the provided column list is empty or the grid name is null or empty, the method will return a response with a data value of 0.
        /// Otherwise, it serializes the column list and grid name into an <see cref="AddGirdColumn"/> object, which is then sent to the API.
        /// If an error occurs during the API call, it logs the error and returns the response with an internal server error status code.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        public async Task<IActionResult> SaveGridColumnDynamic(string gridName, List<GridColumn> columnList)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (columnList.Count() == 0 || string.IsNullOrEmpty(gridName))
                {
                    response.Data = 0;
                    return Json(response);
                }

                AddGirdColumn agc = new AddGirdColumn();
                agc.GridColumn = columnList;
                agc.GridName = gridName;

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
                _logger.LogError($"Common - SaveGridColumnDynamic  {ex.Message}");
                return Json(response);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetIconNotificationList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("Common/GetIconNotificationList", tokenValue);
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
                _logger.LogError($"Common - GetIconNotificationList  {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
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
        [HttpPost]
        public async Task<IActionResult> SaveGridColumnWidth(AddGridColumnRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("Common/SaveGridColumnWidth", requestBody, tokenValue);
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
                _logger.LogError($"Common - SavePOListGridColumnDynamic  {ex}");
                return Json(response);
            }
        }
                /// <summary>
        /// Retrieves a list of sub customers.
        /// </summary>
        /// <remarks>
        /// This method sends a GET request to the "AFENumber/GetSubCustomersByCustomerId" endpoint to fetch all available sub customers.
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
                response = await _apiHelper.GetAsync("Common/GetSubCustomersByCustomerId?customerId=" + customerId, token);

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

        [HttpGet]
        public async Task<IActionResult> CustomerFilterByBranch(List<long> branchIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string queryString = string.Join("&", branchIds.Select(id => $"branchIds={id}"));
                response = await _apiHelper.GetAsync($"Common/GetCustomersListByBranch?{queryString}", tokenValue);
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

    }
}
