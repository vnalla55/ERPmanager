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
    public class MyAccountController : Controller
    {
        private readonly ILogger<MyAccountController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public MyAccountController(ILogger<MyAccountController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves and displays the user's profile information on the index page.
        /// </summary>
        /// <returns>
        /// A view displaying the user's profile information.
        /// If successful, the view will be populated with the user's profile data.
        /// In case of failure or if no data is available, an empty profile view model will be used.
        /// </returns>
        /// <remarks>
        /// This method fetches the user's profile information from the API endpoint "User/AddProfile".
        /// It expects a JSON response containing the user's profile data, which is deserialized into a `UserProfileViewModel` object.
        /// In the event of an error or if the data cannot be retrieved, the view will still be displayed, but with an empty profile view model.
        /// </remarks>
        public async Task<IActionResult> Index()
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("User/AddProfile", tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserProfileViewModel companyViewModel = JsonConvert.DeserializeObject<UserProfileViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(companyViewModel);
                }
                else
                {

                    return View(new UserProfileViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MyAccount - Index  {ex.Message}");
                return View(new UserProfileViewModel());
            }
        }

        /// <summary>
        /// Retrieves a list of counties based on the provided state ID and returns it as a JSON response.
        /// </summary>
        /// <param name="stateId">The ID of the state for which to retrieve the counties.</param>
        /// <returns>
        /// A JSON object containing a list of counties associated with the specified state ID.
        /// If the request is successful, the response will include a list of `SelectListItem` objects representing the counties.
        /// In case of failure or if no data is retrieved, the response will include the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to "JobTicketTaxMaster/FillCountyByStateId" with the provided state ID.
        /// It expects a JSON response containing a list of counties, which is deserialized into a list of `SelectListItem` objects.
        /// If an error occurs during the process, the method logs the error and returns the response with the error details.
        /// </remarks>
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
        /// Retrieves a list of cities based on the provided county ID and returns it as a JSON response.
        /// </summary>
        /// <param name="countyId">The ID of the county for which to retrieve the cities.</param>
        /// <returns>
        /// A JSON object containing a list of cities associated with the specified county ID.
        /// If the request is successful, the response will include a list of `SelectListItem` objects representing the cities.
        /// In case of failure or if no data is retrieved, the response will include the appropriate status code and message.
        /// </returns>
        /// <remarks>
        /// This method makes an API call to "JobTicketTaxMaster/FillCity" with the provided county ID.
        /// It expects a JSON response containing a list of cities, which is deserialized into a list of `SelectListItem` objects.
        /// If an error occurs during the process, the method logs the error and returns the response with the error details.
        /// </remarks>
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
        /// Returns a partial view for changing the user's password.
        /// </summary>
        /// <returns>
        /// A partial view containing a form for changing the user's password.
        /// The view model used for the form is initialized with a new instance of `ChangePasswordViewModel`.
        /// </returns>
        /// <remarks>
        /// This method is used to render a partial view named "_ChangePassword" which provides the UI for users to change their password.
        /// The view model is initialized to ensure that the form has a valid, empty state when presented to the user.
        /// </remarks>
        public IActionResult PasswordChange()
        {
            return PartialView("_ChangePassword", new ChangePasswordViewModel());
        }

        /// <summary>
        /// Handles the password change request submitted by the user.
        /// </summary>
        /// <param name="request">The view model containing the current and new password details.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the password change operation.
        /// If successful, the response contains status information related to the password change.
        /// If unsuccessful, the response contains error details.
        /// </returns>
        /// <remarks>
        /// This method serializes the `ChangePasswordViewModel` into a JSON string and sends it to the server via a POST request.
        /// The server processes the request and returns a response indicating whether the password change was successful.
        /// In case of any errors during the process, the method logs the exception and returns a JSON response containing the error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("User/ChangePassword", requestBody, tokenValue);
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
                _logger.LogError($"MyAccount - ChangePassword  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Handles the request to save or update the user profile information.
        /// </summary>
        /// <param name="request">The view model containing the user profile details, including a potential profile logo file.</param>
        /// <returns>
        /// A JSON response indicating the success or failure of the profile save or update operation.
        /// If successful, the response contains the updated profile information.
        /// If unsuccessful, the response contains error details.
        /// </returns>
        /// <remarks>
        /// This method processes the user profile data submitted through the `UserProfileViewModel`.
        /// If a logo file is included, it is converted to a Base64 string and added to the profile data.
        /// The updated profile information is then sent to the server via a POST request.
        /// The server processes the request and returns a response indicating whether the save or update operation was successful.
        /// On success, the user session is updated with the new profile information.
        /// In case of any errors during the process, the method logs the exception and returns a JSON response containing the error details.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> SaveOrUpdate(UserProfileViewModel request)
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
                response = await _apiHelper.PostAsync("User/ProfileSave", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserSession.FullName = request.FirstName + " " + request.LastName;
                    UserSession.Profile = response.Data;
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

                _logger.LogError($"MyAccount - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }
    }
}
