using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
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
    public class CompanyProfileController : Controller
    {
        private readonly ILogger<CompanyProfileController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public CompanyProfileController(ILogger<CompanyProfileController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Displays the company profile view.
        /// </summary>
        /// <returns>
        /// A view containing the company profile data.
        /// If the API call succeeds and data is returned, the view will be populated with the <see cref="CompanyViewModel"/> data.
        /// If the API call fails or no data is returned, the view will be populated with an empty <see cref="CompanyViewModel"/>.
        /// </returns>
        /// <remarks>
        /// This method performs a GET API call to retrieve the company profile data.
        /// It uses the <see cref="_claimsHelper"/> to get the token from the user claims and then calls the API endpoint to fetch the data.
        /// If the API call succeeds and data is available, the method deserializes the data into a <see cref="CompanyViewModel"/> object and passes it to the view.
        /// If the API call fails or an exception occurs, the method logs the error and returns a view with an empty <see cref="CompanyViewModel"/>.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [ValidateUserPermission("View")]
        public async Task<IActionResult> Index()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("CompanyProfile/Add", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CompanyViewModel companyViewModel = JsonConvert.DeserializeObject<CompanyViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(companyViewModel);
                }
                else
                {

                    return View(new CompanyViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CompanyProfile - Index  {ex.Message}");
                return View(new CompanyViewModel());
            }
        }

        /// <summary>
        /// Retrieves a list of counties for a given state and returns it in JSON format.
        /// </summary>
        /// <param name="stateId">The ID of the state for which to retrieve the counties.</param>
        /// <returns>
        /// A JSON result containing a list of counties as <see cref="SelectListItem"/> objects.
        /// If the API call succeeds, the response will contain the list of counties.
        /// If the API call fails, the response will contain the error information.
        /// </returns>
        /// <remarks>
        /// This method performs a GET API call to retrieve counties based on the provided state ID.
        /// It uses the <see cref="_claimsHelper"/> to get the token from the user claims and then calls the API endpoint to fetch the data.
        /// If the API call succeeds, the method deserializes the data into a list of <see cref="SelectListItem"/> and returns it in JSON format.
        /// If the API call fails or an exception occurs, the method logs the error and returns the JSON response containing the error information.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        public async Task<IActionResult> FillCountyDdl(long stateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/FillCountyByStateId?stateId=" + stateId, tokenValue);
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
                _logger.LogError($"CompanyProfile - FillCountyDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of cities for a given county and returns it in JSON format.
        /// </summary>
        /// <param name="countyId">The ID of the county for which to retrieve the cities.</param>
        /// <returns>
        /// A JSON result containing a list of cities as <see cref="SelectListItem"/> objects.
        /// If the API call succeeds, the response will contain the list of cities.
        /// If the API call fails, the response will contain the error information.
        /// </returns>
        /// <remarks>
        /// This method performs a GET API call to retrieve cities based on the provided county ID.
        /// It uses the <see cref="_claimsHelper"/> to get the token from the user claims and then calls the API endpoint to fetch the data.
        /// If the API call succeeds, the method deserializes the data into a list of <see cref="SelectListItem"/> and returns it in JSON format.
        /// If the API call fails or an exception occurs, the method logs the error and returns the JSON response containing the error information.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        public async Task<IActionResult> FillCityDdl(long countyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("JobTicketTaxMaster/FillCity?countyId=" + countyId, tokenValue);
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
                _logger.LogError($"CompanyProfile - FillCityDdl  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Saves or updates company profile information based on the provided <see cref="CompanyViewModel"/> request.
        /// </summary>
        /// <param name="request">The company profile data to be saved or updated. Includes optional logo file.</param>
        /// <returns>
        /// A JSON result indicating the success or failure of the operation.
        /// If the API call is successful, the response will contain the result of the save or update operation.
        /// If the API call fails, the response will contain error information.
        /// </returns>
        /// <remarks>
        /// This method handles the saving or updating of company profile information, including processing an optional logo file.
        /// If a logo file is provided, it is converted to a Base64 string and included in the request data.
        /// The method performs a POST API call to save or update the company profile using the provided data.
        /// If the API call is successful, the method returns a JSON response containing the result of the operation.
        /// If the API call fails or an exception occurs, the method logs the error and returns a JSON response with error information.
        /// </remarks>
        /// <exception cref="Exception">Logs the exception if an error occurs during the API call.</exception>
        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(CompanyViewModel request)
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
                response = await _apiHelper.PostAsync("CompanyProfile/Save", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ////UserSession.CompanyProfile = response.Data;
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

                _logger.LogError($"CompanyProfile - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }
    }
}
