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
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class DashboardController : Controller
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        public DashboardController(ILogger<DashboardController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        /// <summary>
        /// Retrieves the dashboard data for the user and displays it on the dashboard view.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="ViewResult"/> that renders the dashboard view with the retrieved data if successful.
        /// If the data retrieval fails or no data is returned, the view is rendered with an empty <see cref="UserDashboardViewModel"/>.
        /// In case of an exception, the method logs the error and returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method makes a GET request to the API to fetch the user dashboard data. The data is deserialized into a <see cref="UserDashboardViewModel"/> 
        /// and passed to the view. If the API call fails or an exception occurs, the method handles these scenarios by logging the error 
        /// and returning a JSON response with the error details.
        /// </remarks>
        public IActionResult Index()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.GetAsync("Common/GetUserDashboardData", tokenValue);

                if (response == null)
                {
                    _logger.LogError("DashboardController - Index: API response was null");
                    return View(new UserDashboardViewModel());
                }

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    UserDashboardViewModel data = JsonConvert.DeserializeObject<UserDashboardViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(data);
                }
                else
                {
                    return View(new UserDashboardViewModel());
                }

            }
            catch (Exception ex)
            {
                if (response == null)
                {
                    response = new ApiResponseModel();
                }
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"DashboardController - Index  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves a list of menu items based on the specified menu name.
        /// </summary>
        /// <param name="menuName">The name of the menu for which to retrieve items.</param>
        /// <returns>
        /// Returns a <see cref="JsonResult"/> containing a list of <see cref="SelectListItem"/> objects if the request is successful.
        /// If the request fails or no data is returned, a JSON response with the error details is returned.
        /// In case of an exception, the method logs the error and returns a JSON response with the error details.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API to fetch menu items for the specified menu name. The API response is deserialized 
        /// into a list of <see cref="SelectListItem"/> and returned to the client. If there is an error in retrieving the data or an 
        /// exception occurs, the method handles these scenarios by logging the error and returning a JSON response with the error details.
        /// </remarks>
        public IActionResult GetMenuNames(string menuName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.GetAsync("Common/GetAllMenuItems?menuName=" + menuName, tokenValue);

                if (response == null)
                {
                    _logger.LogError("DashboardController - GetMenuNames: API response was null");
                    return Json(new ApiResponseModel { Code = (int)HttpStatusCode.InternalServerError, Message = "API response was null" });
                }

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
                if (response == null)
                {
                    response = new ApiResponseModel();
                }
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"DashboardController - GetMenuNames  {ex.Message}");
                return Json(response);
            }
        }
    }
}
