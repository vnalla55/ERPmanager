using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ConfigurationController : Controller
    {
        private readonly ILogger<ConfigurationController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public ConfigurationController(ILogger<ConfigurationController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the default view for the controller.
        /// </summary>
        /// <returns>
        /// A view that represents the default page of the controller.
        /// If there is a message stored in <see cref="TempData"/> under the key "Message", it is added to <see cref="ViewBag"/> to be displayed on the view.
        /// </returns>
        /// <remarks>
        /// This method checks if there is a message in <see cref="TempData"/>. If so, it assigns this message to the <see cref="ViewBag.Message"/> property,
        /// which can then be accessed within the view to display notifications or alerts.
        /// </remarks>
        public IActionResult Index()
        {
            if (TempData["Message"] != null)
                ViewBag.Message = (string)TempData["Message"];
            return View();
        }

        /// <summary>
        /// Retrieves the series number settings and returns the data in JSON format.
        /// </summary>
        /// <returns>
        /// A JSON result containing the series number settings as a <see cref="SeriesNoViewModel"/> object and a status code of 200.
        /// If the API call succeeds and data is retrieved, the series number settings are returned.
        /// If the API call fails or no data is retrieved, an empty <see cref="SeriesNoViewModel"/> is returned.
        /// </returns>
        /// <remarks>
        /// This method is secured by the <see cref="ValidateUserPermissionAttribute"/> to ensure only users with the "View" permission can access it.
        /// It performs a GET API call to retrieve the series number settings using the <see cref="_claimsHelper"/> to get the token from the user claims.
        /// If the API call succeeds, the method deserializes the data into a <see cref="SeriesNoViewModel"/> and returns it in JSON format.
        /// If the API call fails or an exception occurs, the method logs the error and returns an empty <see cref="SeriesNoViewModel"/> along with a status code of 200.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> SeriesSetting()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("SeriesNo/GetSeriesNo", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    SeriesNoViewModel seriesNoViewModel = JsonConvert.DeserializeObject<SeriesNoViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = seriesNoViewModel, Code = 200 });
                }
                else
                {
                    return Json(new { data = new SeriesNoViewModel(), Code = 200 });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Configuration - SeriesSetting  {ex.Message}");
                return Json(new { data = new SeriesNoViewModel(), Code = 200 });
            }
        }

        /// <summary>
        /// Saves or updates a SeriesNo record based on the provided view model.
        /// </summary>
        /// <param name="request">The <see cref="SeriesNoViewModel"/> containing the data to save or update.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation.
        /// If the operation is successful, the response will contain the updated data.
        /// If the operation fails, the response will contain error information.
        /// </returns>
        /// <remarks>
        /// This method is protected by the <c>ValidateUserPermission("Add")</c> attribute, which ensures the user has the necessary permissions.
        /// The method uses the <see cref="_claimsHelper"/> to get the token from the user's claims and sends the data to the "SeriesNo/UpdateSeriesNo" API endpoint via a POST request.
        /// If the API call succeeds, the method returns the response data in JSON format.
        /// If the API call fails or an exception occurs, the method logs the error and returns a JSON response containing the error information.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [ValidateUserPermission("Add")]
        public async Task<IActionResult> SaveOrUpdate(SeriesNoViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("SeriesNo/UpdateSeriesNo", requestBody, tokenValue);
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

                _logger.LogError($"Configuration - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the Purchase Order (PO) Profit Margin settings and returns them as a JSON response.
        /// </summary>
        /// <returns>
        /// A JSON result containing the PO Profit Margin settings as <see cref="POProfitMarginViewModel"/>.
        /// If the API call is successful and data is retrieved, the response includes the settings and a status code of 200.
        /// If no data is retrieved or an error occurs, the response contains a new <see cref="POProfitMarginViewModel"/> and a status code of 200.
        /// </returns>
        /// <remarks>
        /// This method performs a GET API call to retrieve the PO Profit Margin settings.
        /// It uses the <see cref="_claimsHelper"/> to obtain the token from the user's claims and calls the API endpoint to fetch the settings.
        /// If the API call is successful, the data is deserialized into a <see cref="POProfitMarginViewModel"/> object and returned in JSON format.
        /// In case of an error or if no data is returned, the method logs the error and returns an empty <see cref="POProfitMarginViewModel"/> object.
        /// </remarks>
        /// <exception cref="Exception">Logs any exception that occurs during the API call.</exception>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> POProfitMarginSetting()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("POProfitMargin/GetPOProfitMarginSetting", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    POProfitMarginViewModel seriesNoViewModel = JsonConvert.DeserializeObject<POProfitMarginViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return Json(new { data = seriesNoViewModel, Code = 200 });
                }
                else
                {
                    return Json(new { data = new POProfitMarginViewModel(), Code = 200 });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Configuration - POProfitMarginSettingSetting  {ex.Message}");
                return Json(new { data = new POProfitMarginViewModel(), Code = 200 });
            }
        }

        /// <summary>
        /// Saves or updates the Purchase Order (PO) profit margin.
        /// </summary>
        /// <param name="request">The <see cref="POProfitMarginViewModel"/> containing the data to save or update.</param>
        /// <returns>
        /// A JSON result indicating the outcome of the operation.
        /// If the API call succeeds, the response will contain the relevant data or a success message.
        /// If the API call fails, the response will contain the error information.
        /// </returns>
        /// <remarks>
        /// This method performs a POST API call to save or update the PO profit margin based on the provided request data.
        /// It uses the <see cref="_claimsHelper"/> to get the token from the user claims and then calls the API endpoint to perform the save or update operation.
        /// If the API call succeeds, the method returns the JSON response containing the relevant data.
        /// If the API call fails or an exception occurs, the method logs the error and returns the JSON response containing the error information.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [ValidateUserPermission("Update")]
        public async Task<IActionResult> SaveOrUpdatePOProfitMargin(POProfitMarginViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("POProfitMargin/UpdatePOProfitMargin", requestBody, tokenValue);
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

                _logger.LogError($"Configuration - SaveOrUpdatePOProfitMargin  {ex.Message}");
                return Json(response);
            }
        }

    }
}
