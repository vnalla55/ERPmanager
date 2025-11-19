using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ApplicationConfigurationController : Controller
    {
        private readonly ILogger<ApplicationConfigurationController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public ApplicationConfigurationController(ILogger<ApplicationConfigurationController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the application configuration view.
        /// </summary>
        /// <returns>
        /// A view containing the application configuration data.
        /// If the API call succeeds and data is returned, the view will be populated with the <see cref="ApplicationConfigurationViewModel"/> data.
        /// If the API call fails or no data is returned, the view will be populated with an empty <see cref="ApplicationConfigurationViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method performs a GET API call to retrieve the application configuration data.
        /// It uses the <see cref="_claimsHelper"/> to get the token from the user claims and then calls the API endpoint to fetch the data.
        /// If the API call succeeds and data is available, the method deserializes the data into a <see cref="ApplicationConfigurationViewModel"/> object and passes it to the view.
        /// If the API call fails or an exception occurs, the method logs the error and returns a view with an empty <see cref="ApplicationConfigurationViewModel"/>.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ApplicationConfiguration/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ApplicationConfigurationViewModel ApplicationConfigurationViewModel = JsonConvert.DeserializeObject<ApplicationConfigurationViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(ApplicationConfigurationViewModel);
                }
                else
                {

                    return View(new ApplicationConfigurationViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ApplicationConfiguration - Index  {ex.Message}");
                return View(new ApplicationConfigurationViewModel());
            }
        }

        /// <summary>
        /// Saves or updates application configuration information based on the provided <see cref="ApplicationConfigurationViewModel"/> request.
        /// </summary>
        /// <param name="request">The application configuration data to be saved or updated. Includes optional logo file.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation.
        /// If the API call is successful, the response will contain the result of the save or update operation.
        /// If the API call fails, the response will contain error information.
        /// </returns>
        /// <remarks>
        /// This method handles the saving or updating of application configuration information, including processing an optional logo file.
        /// If a logo file is provided, it is converted to a Base64 string and included in the request data.
        /// The method performs a POST API call to save or update the application configuration using the provided data.
        /// If the API call is successful, the method returns a JSON response containing the result of the operation.
        /// If the API call fails or an exception occurs, the method logs the error and returns a JSON response with error information.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(ApplicationConfigurationViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request.logofile != null)
                {
                    using var ms = new MemoryStream();
                    request.logofile.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    string base64 = Convert.ToBase64String(fileBytes);
                    ms.Dispose();
                    request.ImageBase64 = base64;
                    request.logofile = null;
                }

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ApplicationConfiguration/Save", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AppConfigThemeColorModel theemecolorModel = JsonConvert.DeserializeObject<AppConfigThemeColorModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    // Set ThemeColor & company Logo in session //
                    UserSession.ThemeColor = theemecolorModel;
                    UserSession.CompanyProfile = theemecolorModel.AppConfigLogo;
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

                _logger.LogError($"ApplicationConfiguration - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }


        /// <summary>
        /// Reset Default Theme Color application configuration information based on the request.
        /// </summary>
        /// <param name="request">The application configuration data to be reset default.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation.
        /// If the API call is successful, the response will contain the result of the Reset Default operation.
        /// If the API call fails, the response will contain error information.
        /// </returns>
        /// <remarks>
        /// This method handles the reset default theme of application configuration information.
        /// The method performs a POST API call to reset default the application configuration using the provided data.
        /// If the API call is successful, the method returns a JSON response containing the result of the operation.
        /// If the API call fails or an exception occurs, the method logs the error and returns a JSON response with error information.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [HttpPost]
        public async Task<IActionResult> ResetDefault(int id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(id, Formatting.Indented);

                response = await _apiHelper.PostAsync("ApplicationConfiguration/Reset?Id=" + id, "", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    AppConfigThemeColorModel theemecolorModel = JsonConvert.DeserializeObject<AppConfigThemeColorModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });

                    // Set ThemeColor & company Logo in session //
                    UserSession.ThemeColor = theemecolorModel;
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

                _logger.LogError($"ApplicationConfiguration - ResetDefault  {ex.Message}");
                return Json(response);
            }
        }
    }
}
